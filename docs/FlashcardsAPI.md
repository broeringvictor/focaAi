# Flashcards API (Active Routes Only)

Base Path:
```
/api/v1/study/flashcards
```

## Endpoints
| Operation | Route | Method | Notes |
|-----------|-------|--------|-------|
| Create Flashcard | /api/v1/study/flashcards | POST | Returns data wrapper with id/title/subjectsId |
| List Flashcards | /api/v1/study/flashcards?subject={int}&page={n}&pageSize={n} | GET | subject optional; pagination; future: sort, includeStatement |
| Get By Id | /api/v1/study/flashcards/{id} | GET | Full details |
| Summary (counts) | /api/v1/study/flashcards/summary | GET | Per subject counts & lastModifiedUtc |
| Update Content (autosave) | /api/v1/study/flashcards/{id}/content | PUT | ETag groundwork |
| Upsert Embedding | /api/v1/study/flashcards/{id}/embedding | PUT | Idempotent recalculation |
| Embedding Status | /api/v1/study/flashcards/{id}/embedding | GET | Status + timestamps |
| Upsert Questions | /api/v1/study/flashcards/{id}/questions | PUT | Body: flashCardId (optional), questionsId[] |
| Delete Flashcard | /api/v1/study/flashcards/{id} | DELETE | Returns id + subjectsId |

All legacy routes have been removed (previous get-all/{LawSubject}, generate-embeddings, has-embeddings, root questions association).

## Request / Response Examples
### Create Flashcard
```http
POST /api/v1/study/flashcards
Content-Type: application/json
{
  "statement": "Explain strict scrutiny.",
  "title": "Strict Scrutiny",
  "subjectsId": 5
}
```
Response:
```json
{
  "isSuccess": true,
  "statusCode": 201,
  "data": {
    "id": "uuid",
    "title": "Strict Scrutiny",
    "subjectsId": 5
  }
}
```

### List Flashcards
```http
GET /api/v1/study/flashcards?subject=5&page=1&pageSize=10
```
Future optional params:
- sort=createdDesc|createdAsc|titleAsc|titleDesc
- includeStatement=false

### Upsert Embedding
```http
PUT /api/v1/study/flashcards/{id}/embedding
```

### Upsert Questions
```http
PUT /api/v1/study/flashcards/{id}/questions
Content-Type: application/json
{
  "flashCardId": "{id}",
  "questionsId": ["q-guid-1", "q-guid-2"]
}
```
Server enforces route id.

## Error Format
```json
{
  "isSuccess": false,
  "statusCode": 400,
  "message": "Human readable error",
  "errorCode": "INVALID_SORT"
}
```

## C# HttpClient Snippet
```csharp
public async Task<IReadOnlyList<FlashcardVm>> ListFlashcardsAsync(HttpClient http, int? subject = null, int page = 1, int pageSize = 10)
{
    var qs = new List<string>{ $"page={page}", $"pageSize={pageSize}" };
    if (subject.HasValue) qs.Add($"subject={subject}");
    var url = "/api/v1/study/flashcards" + (qs.Count > 0 ? "?" + string.Join("&", qs) : string.Empty);
    using var resp = await http.GetAsync(url);
    resp.EnsureSuccessStatusCode();
    var payload = await resp.Content.ReadFromJsonAsync<PaginatedResponse<FlashcardVm>>();
    return payload!.Data;
}
```

## Monitoring
- Track performance of list & summary endpoints.
- Add metrics for embedding recalculation frequency.

## Next Enhancements
- Implement sort & includeStatement
- ETag support for list/summary/content
- Partial update endpoints (PATCH) if needed
