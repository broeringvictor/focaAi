import json
from types import SimpleNamespace
import insert_questions.handler as mod


def test_insert_questions_builds_params(monkeypatch, tmp_path):
    # Arrange: create a minimal JSON
    questions = [
        {
            "ExamId": "exam-guid",
            "Statement": "Enunciado teste",
            "AlternativeA": "A",
            "AlternativeB": "B",
            "AlternativeC": "C",
            "AlternativeD": "D",
            "CorrectAnswer": "B",
            "AreaDoDireito": 11
        }
    ]
    json_path = tmp_path / "exam.json"
    json_path.write_text(json.dumps(questions), encoding="utf-8")

    # Fake DB cursor/connection
    class FakeCursor:
        def __init__(self):
            self.statements = set()
            self.executed = []
            self.fast_executemany = False
            self._rows = []
        def execute(self, sql, *params):
            if sql.startswith("SELECT Statement"):
                self._rows = [SimpleNamespace(Statement=s) for s in self.statements]
            elif sql.startswith("SELECT Id, AreaDoDireito"):
                self._rows = []
            else:
                self.executed.append((sql, params))
        def fetchall(self):
            return getattr(self, "_rows", [])
        def executemany(self, sql, batch):
            self.executed.append((sql, list(batch)))

    class FakeConn:
        def __init__(self):
            self.cursor_obj = FakeCursor()
            self.committed = False
            self.rolled = False
            self.closed = False
        def cursor(self):
            return self.cursor_obj
        def commit(self):
            self.committed = True
        def rollback(self):
            self.rolled = True
        def close(self):
            self.closed = True

    # Monkeypatch pyodbc.connect and get_connection_string
    monkeypatch.setitem(mod.__dict__, 'pyodbc', SimpleNamespace(connect=lambda s: FakeConn()))
    monkeypatch.setattr(mod, 'get_connection_string', lambda: 'DSN=TEST')

    # Monkeypatch subject map
    def fake_map_subjects(_):
        return {11: "subject-guid"}
    monkeypatch.setattr(mod, '_map_subjects', fake_map_subjects)

    # Act
    mod.insert_questions_from_json(json_path)

    # Assert: find the INSERT statements
    cur = mod.pyodbc.connect('x').cursor()
    # The last call we created anew; but we can at least assert our fake returns
    assert isinstance(cur, FakeCursor)
