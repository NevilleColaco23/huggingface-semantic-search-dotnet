# Hugging Face + C# Semantic Search — Complete Beginner Guide

## 1. Why did we start this?

The objective was not simply to create a Hugging Face account.

We wanted to strengthen a software-engineering portfolio by demonstrating how modern AI technology can be integrated into a real .NET application.

The project we chose was:

> **Semantic Search using C#, .NET 10, Hugging Face and ONNX Runtime**

Instead of only listing:

`Hugging Face | AI | Embeddings | ONNX`

on a CV, this project provides working code that demonstrates those concepts.

---

## 2. What is Hugging Face?

Hugging Face is a major AI/ML platform and ecosystem.

A very simple comparison is:

> **GitHub is a hub for software code.**  
> **Hugging Face is a hub for AI models, datasets and AI applications.**

On GitHub you might find:

```text
ASP.NET project
Angular project
Dockerfile
Kubernetes YAML
Libraries
```

On Hugging Face you will find things such as:

```text
AI models
Datasets
Model documentation
AI demos
Model files
ML libraries
```

Hugging Face itself is **not one giant AI model**.

It is a platform containing models created by many organizations and individuals.

```text
                Hugging Face
                     |
              Hugging Face Hub
                     |
        +------------+------------+
        |            |            |
      Models      Datasets      Spaces
```

---

## 3. What is the Hugging Face Hub?

The **Hub** is the central place where AI assets can be published, discovered and shared.

The most important part for our project is:

**Models**

There are models for many different tasks:

```text
Text → Text generation

Text → Embeddings

Text → Sentiment

Text → Translation

Image → Classification

Text → Image

Audio → Text
```

A useful AI-engineering principle is:

> First determine the **task**, then choose an appropriate model.

For our project, we needed:

**sentence embeddings / semantic similarity**

---

## 4. What model did we choose?

We selected:

**`sentence-transformers/all-MiniLM-L6-v2`**

Its name has two parts:

```text
sentence-transformers / all-MiniLM-L6-v2
         ↑                    ↑
   organization          model name
```

This is similar to:

```text
GitHubUsername / RepositoryName
```

This model is useful for:

- sentence similarity
- semantic search
- clustering
- embeddings

It is **not primarily a ChatGPT-like model**.

We are not asking it:

> Write me an article about Kubernetes.

We are asking it:

> Convert this sentence into numbers representing its meaning.

---

## 5. What is an embedding?

This is one of the most important concepts in the project.

Take this sentence:

> Kubernetes orchestrates containerized applications.

The embedding model converts it into numbers:

```text
"Kubernetes orchestrates containerized applications."
                     |
                     v
              Embedding Model
                     |
                     v
[0.023, -0.181, 0.071, 0.329, ....]
```

Our chosen model produces:

**384 numbers**

Therefore:

```text
Sentence
   ↓
all-MiniLM-L6-v2
   ↓
384-dimensional vector
```

That vector is called an **embedding**.

---

## 6. Why convert text into numbers?

Because computers can perform mathematical comparisons between numbers.

Suppose we have:

```text
Sentence A:

"Kubernetes manages containerized applications."


Sentence B:

"I need technology for managing containers."
```

The words are not identical, but their meanings are related.

An embedding model tries to place semantically similar text **close together in vector space**.

Conceptually:

```text
"I need technology for managing containers."
             ●

          ●
"Kubernetes orchestrates containers."




                                      ●
                           "I enjoy Italian food."
```

The first two vectors should be relatively close.

The food-related sentence should be much further away.

This is the basis of **semantic search**.

---

## 7. Keyword search vs semantic search

Traditional keyword search focuses mainly on matching words.

Suppose the query is:

> How can I manage containers?

Our document says:

> Kubernetes orchestrates containerized applications.

There is no exact word match between:

```text
manage
```

and:

```text
orchestrates
```

Yet a human understands that the concepts are related.

Semantic search tries to capture that meaning.

That is why our model correctly ranked the Kubernetes sentence highest.

---

## 8. What did we first test on Hugging Face?

Before writing C#, we used the model directly from the Hugging Face page.

Our query was:

> I am looking for a technology to manage containers.

We compared it against:

```text
Kubernetes orchestrates containerized applications.

ASP.NET Core is used to build web APIs.

Cosmos DB is a NoSQL database.
```

Hugging Face produced similarity scores.

The Kubernetes sentence received the highest score.

That confirmed the model was suitable for our task.

---

## 9. What does a similarity score mean?

Suppose the results are:

```text
Kubernetes    → 0.58
ASP.NET       → 0.15
Cosmos DB     → 0.17
```

The important point is:

> **0.58 does NOT mean the AI is 58% confident.**

It is not a probability.

It is a **similarity measurement** between vectors.

Higher similarity means the two vectors are more closely related according to the chosen similarity metric.

---

## 10. What files make up a Hugging Face model?

We opened the **Files and versions** section.

A model repository contains different files, for example:

```text
config.json

model.safetensors

pytorch_model.bin

tokenizer.json

tokenizer_config.json

vocab.txt

special_tokens_map.json

onnx/
```

Different files have different responsibilities.

---

## 11. Model weights

Files such as:

```text
model.safetensors
pytorch_model.bin
```

contain the trained **model weights / parameters**.

During training, the neural network learns millions of parameter values.

Very simplified:

```text
Model architecture
        +
learned parameters
        =
trained model
```

Our MiniLM model has roughly **22 million parameters**.

We did not train those parameters ourselves.

We are using an already-trained model.

---

## 12. What is the tokenizer?

The neural network does not directly understand this:

```text
"How can I manage containers?"
```

It expects numbers.

The **tokenizer** converts text into tokens and token IDs.

Conceptually:

```text
"How can I manage containers?"
             ↓
          Tokenizer
             ↓
how
can
i
manage
containers
?
             ↓
          Token IDs
             ↓
101, 2129, 2064, ...
```

Those integers are what the neural network receives.

---

## 13. What is `vocab.txt`?

The model repository contains:

```text
vocab.txt
```

This vocabulary maps tokens to numerical IDs.

Very simplified:

```text
"manage"
   ↓
6133

"containers"
   ↓
16143
```

The actual mapping comes from the model's vocabulary.

That is why we do not invent token IDs ourselves.

---

## 14. What are `[CLS]` and `[SEP]`?

When we tested our tokenizer, we got:

```text
101, ..., 102
```

For BERT-style tokenization:

```text
101 = [CLS]
102 = [SEP]
```

Conceptually:

```text
[CLS]
I
am
looking
for
...
containers
.
[SEP]
```

These are **special tokens** expected by BERT-family models.

At one point, we accidentally got:

```text
101, 101, ..., 102, 102
```

because special tokens were being added twice.

We fixed that.

This demonstrates an important rule:

> Model preprocessing must match what the model expects.

---

## 15. What is ONNX?

**ONNX** stands for:

> Open Neural Network Exchange

It is a standardized format for representing trained machine-learning models.

A simplified view is:

```text
Model created in an ML framework
          ↓
       exported
          ↓
      model.onnx
          ↓
   compatible runtime
```

This was useful for us because the Hugging Face ecosystem is heavily Python-oriented, while our application is C#/.NET.

ONNX provides a bridge.

---

## 16. What is ONNX Runtime?

We installed:

```text
Microsoft.ML.OnnxRuntime
```

This is the execution engine that allows our C# application to load and run:

```text
model.onnx
```

So the flow becomes:

```text
Hugging Face
      ↓
all-MiniLM-L6-v2
      ↓
model.onnx
      ↓
Microsoft ONNX Runtime
      ↓
C#
```

This allows us to stay within the .NET ecosystem.

---

## 17. Why did we choose `model.onnx`?

Inside the model's `onnx` directory, there were several variants:

```text
model.onnx

model_O1.onnx

model_O2.onnx

model_qint8_arm64.onnx

model_qint8_avx512.onnx
```

Some versions are optimized for different hardware or performance characteristics.

We deliberately chose:

```text
model.onnx
```

because we wanted to learn the basic inference pipeline first.

We did not want CPU-specific optimizations or quantization to complicate the exercise.

---

## 18. What is quantization?

Some ONNX files had names such as `qint8`.

Quantization represents model values using lower precision.

Very simplified:

```text
Full precision model
       ↓
Quantization
       ↓
Smaller model
       +
potentially faster inference
```

There can be trade-offs involving precision, compatibility and hardware support.

For our first project, we did not need it.

---

## 19. What did we create in .NET?

We created:

```text
HuggingFaceSemanticSearch
```

with an ASP.NET Core API:

```text
SemanticSearch.Api
```

using:

**.NET 10**

We installed:

```text
Microsoft.ML.OnnxRuntime
Microsoft.ML.Tokenizers
```

---

## 20. Why `Microsoft.ML.Tokenizers`?

We needed C# to perform the BERT-compatible tokenization expected by MiniLM.

We used:

```text
BertTokenizer
```

together with the model's:

```text
vocab.txt
```

So:

```text
C# string
    ↓
BertTokenizer
    ↓
MiniLM vocabulary
    ↓
token IDs
```

---

## 21. We inspected the ONNX model

Before trying to run the model, we created a `ModelInspector`.

The model told us it expects these inputs:

```text
input_ids
attention_mask
token_type_ids
```

and produces:

```text
last_hidden_state
```

This is important because an ONNX model has a defined **input/output contract**.

---

## 22. What are `input_ids`?

These are the token IDs generated by the tokenizer.

For example:

```text
"I am looking for a technology to manage containers."
```

became:

```text
101,
1045,
2572,
2559,
2005,
1037,
2974,
2000,
6133,
16143,
1012,
102
```

These values become the model's:

```text
input_ids
```

---

## 23. What is `attention_mask`?

Suppose two sentences have different lengths:

```text
Sentence A = 5 tokens
Sentence B = 8 tokens
```

When processing them together, padding may be required:

```text
A:

token token token token token PAD PAD PAD

B:

token token token token token token token token
```

The attention mask tells the model which positions contain real tokens.

Typically:

```text
1 = real token
0 = padding
```

For example:

```text
[1,1,1,1,1,0,0,0]
```

means:

> Pay attention to the first five positions; the remaining three are padding.

Our current implementation processes one sentence at a time without padding, so the attention mask contains all `1`s.

---

## 24. What are `token_type_ids`?

BERT-style architectures can process sentence pairs.

For example:

```text
Sentence A + Sentence B
```

`token_type_ids` can help distinguish which tokens belong to which segment.

Our use case uses only a single sentence.

Therefore our current values are simply:

```text
0,0,0,0,0,0...
```

---

## 25. What does the model return?

Our ONNX model returns:

```text
last_hidden_state
```

with shape:

```text
[batch_size, sequence_length, 384]
```

This means the model does not immediately give us one 384-number sentence embedding.

Instead, it effectively gives:

```text
Token 1 → 384 numbers
Token 2 → 384 numbers
Token 3 → 384 numbers
Token 4 → 384 numbers
...
```

So we need another step.

---

## 26. What is pooling?

We need **one vector representing the whole sentence**.

We use **mean pooling**.

Very simplified:

```text
Token 1 vector ─┐
Token 2 vector  │
Token 3 vector  ├── average ──→ sentence vector
Token 4 vector  │
Token 5 vector ─┘
```

The result becomes:

```text
Sentence
   ↓
384 numbers
```

That is our final sentence embedding.

---

## 27. What is normalization?

After pooling, we normalize the vector.

Conceptually, we keep its direction while scaling its magnitude to approximately:

```text
1
```

So:

```text
|embedding| = 1
```

This makes similarity calculation easier.

---

## 28. What is cosine similarity?

Now we have two embeddings:

```text
Query vector A

Document vector B
```

We need to determine how similar their directions are.

A common metric is:

**Cosine similarity**

Mathematically:

```text
                    A · B
similarity = -------------------
                 |A| × |B|
```

Because we normalize our vectors:

```text
|A| = 1
|B| = 1
```

the calculation simplifies to:

```text
A · B
```

which is the **dot product**.

That is why our C# `SemanticSimilarity` implementation is relatively simple.

---

## 29. Our first successful embedding

Our C# application successfully produced:

```text
Embedding dimensions: 384
```

followed by values such as:

```text
0.024181
0.033170
-0.021222
...
```

At that point, the complete flow was:

```text
C#
 ↓
Tokenizer
 ↓
ONNX Runtime
 ↓
Hugging Face MiniLM
 ↓
Mean pooling
 ↓
Normalization
 ↓
384-dimensional embedding
```

No Python application was required.

---

## 30. Then we built semantic search

We used three documents:

```text
Kubernetes orchestrates containerized applications.

ASP.NET Core is used to build web APIs.

Cosmos DB is a NoSQL database.
```

Then we searched for:

```text
How can I manage containers?
```

Our API generated an embedding for the query.

It compared that query embedding with the document embeddings.

The best result was:

```text
Kubernetes orchestrates containerized applications.
```

with similarity:

```text
0.5520485
```

That means semantic search was successfully working completely from C#.

---

## 31. We exposed it through an API

We created:

```text
POST /search
```

Request:

```json
{
  "query": "How can I manage containers?"
}
```

Response:

```json
{
  "text": "Kubernetes orchestrates containerized applications.",
  "similarity": 0.5520485
}
```

The full API flow is:

```text
Client
   ↓
POST /search
   ↓
ASP.NET Core
   ↓
SemanticSearchService
   ↓
MiniLmEmbeddingService
   ↓
ONNX Runtime
   ↓
MiniLM
   ↓
Embedding
   ↓
Similarity
   ↓
Search result
```

---

## 32. What is `MiniLmEmbeddingService`?

This is our main AI integration service.

Its responsibility is approximately:

```text
Text
 ↓
Tokenize
 ↓
Create ONNX tensors
 ↓
Run model
 ↓
Mean pooling
 ↓
Normalize
 ↓
Return embedding
```

In simple terms:

> Give me text and I will give you a 384-dimensional embedding.

---

## 33. What is `SemanticSearchService`?

This service handles the actual search logic.

Its responsibility is:

```text
Query
 ↓
Generate query embedding
 ↓
Compare against document embeddings
 ↓
Find highest similarity
 ↓
Return document
```

So we separated:

**Embedding generation**

from:

**Search logic**

This is cleaner software architecture.

---

## 34. Why did we precompute document embeddings?

Initially, every request did this:

```text
Query arrives
     ↓
Generate query embedding

Generate Kubernetes embedding

Generate ASP.NET embedding

Generate Cosmos DB embedding

Compare
```

That is wasteful because the documents have not changed.

So we changed the architecture.

At application initialization:

```text
Documents
    ↓
MiniLM
    ↓
Embeddings
    ↓
Store in memory
```

Then when a search query arrives:

```text
Query
 ↓
Generate query embedding
 ↓
Compare against existing document vectors
 ↓
Result
```

This is much more efficient.

---

## 35. This introduces a major vector-search concept

This pattern is similar to what happens with vector databases.

You generally do not want:

```text
Query arrives
 ↓
Generate embeddings for entire database
 ↓
Search
```

Instead, you normally have an ingestion stage:

```text
                INGESTION

Documents
    ↓
Embedding model
    ↓
Vectors
    ↓
Store vectors
```

Then later:

```text
                 SEARCH

User query
    ↓
Embedding model
    ↓
Query vector
    ↓
Search stored vectors
    ↓
Nearest vectors
    ↓
Relevant documents
```

This is a fundamental concept in vector search.

---

## 36. How does Cosmos DB fit into this?

Right now our vectors are stored simply **in memory**.

Conceptually:

```text
C# memory

Document
+
float[384]
```

That is perfectly fine for three documents.

But imagine:

```text
10 documents
1,000 documents
1,000,000 documents
```

Our simple in-memory comparison eventually becomes inappropriate.

That is where vector-capable storage and search systems come in.

For example:

```text
Document
   ↓
Embedding
   ↓
Cosmos DB
   ↓
Vector stored
```

Then:

```text
Question
   ↓
Embedding
   ↓
Cosmos DB vector search
   ↓
Nearest documents
```

---

## 37. How does RAG fit into this?

Our project currently ends here:

```text
Question
   ↓
Embedding
   ↓
Semantic search
   ↓
Relevant document
```

RAG adds another major component:

**LLM**

So the flow becomes:

```text
Question
   ↓
Embedding
   ↓
Vector Search
   ↓
Relevant Documents
   ↓
LLM
   ↓
Generated Answer
```

That is the basic idea behind:

**Retrieval-Augmented Generation (RAG)**

The retrieval part is what our current project is beginning to build.

---

## 38. Hugging Face vs Microsoft Foundry

There is overlap, but they are different ecosystems.

### Hugging Face

Strong focus on:

```text
Open models
Model sharing
Datasets
ML ecosystem
Community
Model repositories
```

### Microsoft Foundry

Strong focus on:

```text
Enterprise AI applications
Azure integration
Managed models/services
Identity
Security
Deployment
Monitoring
Agents
Enterprise AI lifecycle
```

Our current project uses Hugging Face to obtain the pretrained model.

---

## 39. Are we calling Hugging Face every time `/search` runs?

**No.**

This is an important distinction.

Our architecture is not:

```text
C#
 ↓
Internet
 ↓
Hugging Face API
 ↓
Embedding
```

Instead:

```text
Hugging Face
     ↓
download model once
     ↓

OUR COMPUTER

C#
 ↓
model.onnx
 ↓
ONNX Runtime
 ↓
Embedding
```

The inference happens **locally**.

That means our current application does not need to make a paid Hugging Face inference request every time someone searches.

---

## 40. Why did we not commit `model.onnx` to GitHub?

The ONNX model is around 90 MB.

There is little reason to duplicate that large model binary in our Git repository when it already exists publicly on Hugging Face.

So our `.gitignore` excludes the ONNX model file.

The README explains how to download the model and place it in the correct folder.

That keeps the Git repository cleaner.

---

## 41. Why did we create a GitHub repository?

We created:

**`huggingface-semantic-search-dotnet`**

The purpose is not only to store code.

It is also a portfolio project.

The repository demonstrates:

```text
.NET 10
C#
ASP.NET Core
Hugging Face
ONNX
Tokenization
Embeddings
Semantic search
Vector similarity
AI integration
```

That is much stronger than merely listing these technologies in a skills section.

---

## 42. Why did we write the README carefully?

A recruiter or developer looking at GitHub may not spend 30 minutes reading the source code.

The README quickly explains:

- What did you build?
- Why did you build it?
- What technologies did you use?
- How does it work?
- How can someone run it?
- What are the next improvements?

We deliberately wrote the README in a developer-oriented style rather than making it read like a generic tutorial.

---

## 43. What have we actually accomplished?

The current architecture is:

```text
                     USER

         "How can I manage containers?"
                       |
                       v
                 POST /search
                       |
                       v
                ASP.NET Core
                       |
                       v
               BERT Tokenizer
                       |
                       v
        input_ids / attention_mask
             / token_type_ids
                       |
                       v
               ONNX Runtime
                       |
                       v
       Hugging Face all-MiniLM-L6-v2
                       |
                       v
             Token Representations
                       |
                       v
                 Mean Pooling
                       |
                       v
              384-D Embedding
                       |
                       v
                Normalization
                       |
                       v
              Cosine Similarity
                       |
                       v
             Document Embeddings
                       |
                       v
                 Best Match
                       |
                       v
 "Kubernetes orchestrates containerized applications."
```

---

## 44. The most important concepts to remember

### Hugging Face

A platform and ecosystem containing AI models, datasets and AI applications.

### Model

A trained neural network that we can use for a particular task.

### MiniLM

The particular model we are currently using.

### Tokenizer

Converts text into the numeric tokens/IDs expected by the model.

### Embedding

A numerical vector representing the meaning of text.

### 384 dimensions

Our MiniLM model represents a sentence using 384 floating-point values.

### ONNX

A portable model format.

### ONNX Runtime

Executes the ONNX model from our C# application.

### Pooling

Combines token-level vectors into one sentence-level vector.

### Normalization

Scales the vector to unit length.

### Cosine similarity

Measures similarity between vectors.

### Semantic search

Searches based on meaning rather than only exact keyword matches.

### Precomputed embeddings

Calculate document embeddings once rather than regenerating them for every query.

### Vector database

Stores and searches large numbers of vectors efficiently.

### Top-K

Return the K most similar results.

### RAG

Retrieve relevant information and provide it to an LLM so it can generate a grounded answer.

---

## 45. Where we are right now

```text
Hugging Face basics                    ✅
        ↓
Choose embedding model                 ✅
        ↓
Understand model repository            ✅
        ↓
Download ONNX model                    ✅
        ↓
Create .NET 10 API                     ✅
        ↓
ONNX Runtime                           ✅
        ↓
BERT tokenization                      ✅
        ↓
Generate embeddings                    ✅
        ↓
Mean pooling                           ✅
        ↓
Normalization                          ✅
        ↓
Cosine similarity                      ✅
        ↓
Semantic search                        ✅
        ↓
POST /search                           ✅
        ↓
Precompute document embeddings         ✅
        ↓
GitHub repository                      ✅
        ↓
Developer README                       ✅
        ↓
Top-K search                           ← NEXT
        ↓
Larger document collection
        ↓
Vector storage/database
        ↓
Potential RAG extension
```

## Final takeaway

We did not simply call a black-box AI API and stop there.

We deliberately went underneath the abstraction and learned the full flow:

```text
Text
 ↓
Tokenization
 ↓
ONNX tensors
 ↓
Model inference
 ↓
Token-level representations
 ↓
Mean pooling
 ↓
Normalization
 ↓
Sentence embedding
 ↓
Vector comparison
 ↓
Semantic search
```

That understanding is especially valuable for a .NET developer who wants to show practical AI-integration skills rather than only theoretical familiarity with AI tools.
