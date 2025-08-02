import sys
import json
from transformers import pipeline

classifier = pipeline("sentiment-analysis")

text = sys.argv[1]
result = classifier(text)[0]

print(json.dumps({
    "label": result["label"],
    "score": float(result["score"])
}))