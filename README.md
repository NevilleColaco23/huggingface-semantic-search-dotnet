\# Hugging Face Semantic Search with .NET



A small .NET 10 project exploring how Hugging Face embedding models can be integrated into a C# application using ONNX Runtime.



The API uses `sentence-transformers/all-MiniLM-L6-v2` to generate sentence embeddings locally and performs semantic search using cosine similarity.



\## Tech Stack



\- .NET 10 / ASP.NET Core

\- C#

\- Hugging Face

\- `sentence-transformers/all-MiniLM-L6-v2`

\- Microsoft.ML.OnnxRuntime

\- Microsoft.ML.Tokenizers

\- ONNX

\- Sentence embeddings

\- Cosine similarity



\## How It Works



The search flow is:



```text

Query

&#x20; ↓

BERT Tokenizer

&#x20; ↓

input\_ids + attention\_mask + token\_type\_ids

&#x20; ↓

MiniLM (ONNX)

&#x20; ↓

Token embeddings

&#x20; ↓

Mean pooling

&#x20; ↓

384-dimensional sentence embedding

&#x20; ↓

Normalization

&#x20; ↓

Cosine similarity

&#x20; ↓

Best matching document

```



The model runs locally through ONNX Runtime, so the application does not depend on a hosted inference API.



\## Example



Given the query:



```text

How can I manage containers?

```



and the following documents:



```text

Kubernetes orchestrates containerized applications.

ASP.NET Core is used to build web APIs.

Cosmos DB is a NoSQL database.

```



the API returns:



```json

{

&#x20; "text": "Kubernetes orchestrates containerized applications.",

&#x20; "similarity": 0.5520485

}

```



The query and result do not need to contain the same keywords. Their embeddings are compared based on semantic similarity.



\## API



\### POST `/search`



Request:



```json

{

&#x20; "query": "How can I manage containers?"

}

```



Response:



```json

{

&#x20; "text": "Kubernetes orchestrates containerized applications.",

&#x20; "similarity": 0.5520485

}

```



\## Running Locally



\### Prerequisites



\- .NET 10 SDK

\- Git



Clone the repository:



```bash

git clone https://github.com/NevilleColaco23/huggingface-semantic-search-dotnet.git

cd huggingface-semantic-search-dotnet

```



\## Model Setup



The ONNX model is not committed to the repository because of its size.



The model used by the project is:



```text

sentence-transformers/all-MiniLM-L6-v2

```



Download `onnx/model.onnx` from the model repository on Hugging Face and place it here:



```text

SemanticSearch.Api/AI/all-MiniLM-L6-v2/model.onnx

```



The model directory should then look like:



```text

AI/all-MiniLM-L6-v2/

├── model.onnx

├── config.json

├── tokenizer.json

├── tokenizer\_config.json

├── special\_tokens\_map.json

└── vocab.txt

```



Run the API:



```bash

cd SemanticSearch.Api

dotnet restore

dotnet run

```



ASP.NET Core will print the local URL in the console.



\## Test the Search API



Example using PowerShell:



```powershell

$body = @{

&#x20;   query = "How can I manage containers?"

} | ConvertTo-Json



Invoke-RestMethod `

&#x20;   -Uri "http://localhost:5162/search" `

&#x20;   -Method Post `

&#x20;   -ContentType "application/json" `

&#x20;   -Body $body

```



> The port may differ depending on the local launch configuration.



\## Implementation Notes



`all-MiniLM-L6-v2` produces a 384-dimensional representation for each token.



The application performs mean pooling over the token representations to produce a single sentence embedding and then normalizes the resulting vector.



Because the vectors are normalized, cosine similarity can be calculated using their dot product.



The current implementation keeps a small set of documents in memory and generates their embeddings during search.



\## Next Steps



\- Precompute document embeddings instead of generating them for every request

\- Return ranked top-K results

\- Move the document collection out of the service

\- Add persistent vector storage

\- Experiment with a vector database

\- Add Docker support

\- Explore using the search pipeline as the retrieval component of a RAG application



\## Why This Project?



I primarily work with .NET, and I wanted to understand what happens below the abstraction provided by hosted AI services and SDKs.



Instead of calling an external embedding API, this project runs a Hugging Face model directly from C# and implements the embedding and similarity-search pipeline locally.



It is also a practical exercise in working with tokenization, ONNX inference, embeddings, pooling, normalization, and vector similarity from the .NET ecosystem.

