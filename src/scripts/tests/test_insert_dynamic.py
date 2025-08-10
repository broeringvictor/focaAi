import json
from types import SimpleNamespace
import insert_questions.insert_questions as dyn

# Helpers -----------------------------------------------------------------

class FakeProgrammingError(Exception):
    pass

class FakeCursor:
    def __init__(self, question_columns, existing_statements=None, subjects_rows=None):
        self.executed = []
        self.fast_executemany = False
        self._rows = []
        self._question_columns = question_columns
        self._existing_statements = existing_statements or set()
        # subjects_rows: list of (Id, AreaDoDireito)
        self._subjects_rows = subjects_rows or []
        self.description = None

    def execute(self, sql, *params):
        sql_upper = sql.upper().strip()
        if sql_upper.startswith("SELECT * FROM QUESTION WHERE 1=0" ):
            # Build description like pyodbc: sequence of tuples where first item is column name
            self.description = [(c,) for c in self._question_columns]
        elif sql_upper.startswith("SELECT STATEMENT FROM QUESTION"):
            self._rows = [SimpleNamespace(Statement=s) for s in self._existing_statements]
        elif sql_upper.startswith("SELECT ID, AREADODIREITO FROM SUBJECTS"):
            self._rows = [SimpleNamespace(Id=i, AreaDoDireito=a) for (i,a) in self._subjects_rows]
        else:
            # treat as insert or other
            self.executed.append((sql.strip(), params))

    def fetchall(self):
        return getattr(self, '_rows', [])

    def executemany(self, sql, batch):
        self.executed.append((sql.strip(), list(batch)))

class FakeConn:
    def __init__(self, cursor: FakeCursor):
        self._cursor = cursor
        self.closed = False
        self._committed = False
        self._rolled = False
    def cursor(self):
        return self._cursor
    def commit(self):
        self._committed = True
    def rollback(self):
        self._rolled = True
    def close(self):
        self.closed = True

# Fixtures-like builders ---------------------------------------------------

def make_env(monkeypatch, question_columns, existing=None, subjects=None, raise_subjects=False):
    cur = FakeCursor(question_columns, existing_statements=existing, subjects_rows=subjects)

    class FakePyodbcModule:
        ProgrammingError = FakeProgrammingError
        def connect(self, *_):
            # if should raise when querying subjects
            if raise_subjects:
                # monkeypatch cursor.execute to raise on subject select
                orig_execute = cur.execute
                def wrapped(sql, *params):
                    if sql.upper().startswith("SELECT ID, AREADODIREITO FROM SUBJECTS"):
                        raise FakeProgrammingError("no table")
                    return orig_execute(sql, *params)
                cur.execute = wrapped
            return FakeConn(cur)
    monkeypatch.setattr(dyn, 'pyodbc', FakePyodbcModule())
    monkeypatch.setattr(dyn, 'get_connection_string', lambda: 'DSN=TEST')
    return cur

# Tests --------------------------------------------------------------------

def test_build_insert_payload_without_subjects(monkeypatch):
    # No SubjectsId column; should include AreaId / ClusterId / ExamId if present
    cols = {"Id","Statement","AlternativeA","AlternativeB","AlternativeC","AlternativeD","CorrectAnswer","AreaId","ClusterId","ExamId"}
    make_env(monkeypatch, question_columns=cols)
    existing = set()
    q = {
        "Statement":"Teste X",
        "AlternativeA":"A","AlternativeB":"B","AlternativeC":"C","AlternativeD":"D",
        "CorrectAnswer":"A","AreaDoDireito": 5, "ClusterId": 2, "ExamId": 10
    }
    payload = dyn.build_insert_payload(q, subjects_map={}, existing_statements=existing, available_columns=cols)
    assert payload is not None
    used_cols, values = payload
    assert "SubjectsId" not in used_cols
    assert "AreaId" in used_cols and "ClusterId" in used_cols and "ExamId" in used_cols
    assert len(used_cols) == len(values)


def test_build_insert_payload_with_subjects_and_mapping(monkeypatch):
    cols = {"Id","Statement","AlternativeA","AlternativeB","AlternativeC","AlternativeD","CorrectAnswer","SubjectsId","ExamId"}
    make_env(monkeypatch, question_columns=cols, subjects=[("sub-guid", 3)])
    q = {"Statement":"S","AlternativeA":"A","AlternativeB":"B","AlternativeC":"C","AlternativeD":"D","CorrectAnswer":"B","AreaDoDireito":3,"ExamId":1}
    payload = dyn.build_insert_payload(q, subjects_map={3:"sub-guid"}, existing_statements=set(), available_columns=cols)
    assert payload is not None
    used_cols, _ = payload
    assert "SubjectsId" in used_cols


def test_build_insert_payload_skips_when_subject_mapping_missing(monkeypatch):
    cols = {"Id","Statement","AlternativeA","AlternativeB","AlternativeC","AlternativeD","CorrectAnswer","SubjectsId"}
    make_env(monkeypatch, question_columns=cols, subjects=[("sub-guid", 1)])
    q = {"Statement":"S","AlternativeA":"A","AlternativeB":"B","AlternativeC":"C","AlternativeD":"D","CorrectAnswer":"C","AreaDoDireito":99}
    payload = dyn.build_insert_payload(q, subjects_map={1:"sub-guid"}, existing_statements=set(), available_columns=cols)
    assert payload is None  # sem mapping válido


def test_main_inserts_without_subjects_column(monkeypatch, tmp_path):
    cols = {"Id","Statement","AlternativeA","AlternativeB","AlternativeC","AlternativeD","CorrectAnswer","AreaId","ClusterId","ExamId"}
    cur = make_env(monkeypatch, question_columns=cols)
    # criar 2 arquivos de questão
    q1 = {
        "Statement":"Q1 teste","AlternativeA":"A","AlternativeB":"B","AlternativeC":"C","AlternativeD":"D","CorrectAnswer":"A","AreaDoDireito":7,"ClusterId":1,"ExamId":55
    }
    q2 = {
        "Statement":"Q2 teste","AlternativeA":"A","AlternativeB":"B","AlternativeC":"C","AlternativeD":"D","CorrectAnswer":"B","AreaDoDireito":8,"ClusterId":1,"ExamId":55
    }
    (tmp_path / "q1.json").write_text(json.dumps(q1), encoding="utf-8")
    (tmp_path / "q2.json").write_text(json.dumps(q2), encoding="utf-8")

    dyn.main(tmp_path)

    # Deve haver pelo menos 1 executemany (agrupado por colunas)
    inserts = [e for e in cur.executed if e[0].startswith("INSERT INTO Question")]
    assert inserts, "Nenhum INSERT executado"
    # Verifica que SubjectsId não aparece no SQL
    for sql, batch in inserts:
        assert "SubjectsId" not in sql
        # cada linha deve possuir mesma quantidade de valores que colunas
        col_part = sql.split("(")[1].split(")")[0].split(",")
        num_cols = len(col_part)
        for row in batch:
            assert len(row) == num_cols


def test_main_handles_missing_subjects_table_gracefully(monkeypatch, tmp_path):
    # SubjectsId está presente nas colunas mas SELECT falhará -> create_subjects_map retorna {}
    cols = {"Id","Statement","AlternativeA","AlternativeB","AlternativeC","AlternativeD","CorrectAnswer","SubjectsId","ExamId"}
    cur = make_env(monkeypatch, question_columns=cols, raise_subjects=True)
    q = {"Statement":"AAA","AlternativeA":"A","AlternativeB":"B","AlternativeC":"C","AlternativeD":"D","CorrectAnswer":"A","AreaDoDireito":1,"ExamId":9}
    (tmp_path / "q.json").write_text(json.dumps(q), encoding="utf-8")
    dyn.main(tmp_path)
    # Sem mapping -> nenhuma inserção porque build_insert_payload retornará None
    inserts = [e for e in cur.executed if e[0].startswith("INSERT INTO Question")]
    assert not inserts

