# Daily couples questions

The API adds one random question to the shared list (`GET /questions`) at startup if
the current UTC day has no question. It checks again at the next UTC midnight while
running. A question already in the database for that UTC day counts, so restarting
doesn't add another. Days when the API was offline are not backfilled.

The [question catalog](Data/couples-questions.json) contains 428 prompts across
sixteen categories, ranging from lighthearted to deeply personal. The worker draws from the full catalog, skipping any prompt
whose text is already in the database. When all prompts have been used, it logs a
warning and leaves the list unchanged. Some prompts cover intimate subjects;
either partner can skip any question they don't want to discuss.

To add prompts, edit the catalog and rebuild or republish the API. Categories are for
organizing the file; they do not affect selection. Keep the text of already-used
prompts unchanged to preserve repeat detection.
