import sys
import json
from transformers import AutoTokenizer, AutoModelForSequenceClassification, pipeline

# Model with NEGATIVE, NEUTRAL, POSITIVE
model_name = "cardiffnlp/twitter-roberta-base-sentiment"
tokenizer = AutoTokenizer.from_pretrained(model_name)
model = AutoModelForSequenceClassification.from_pretrained(model_name)

id2label = {0: "NEGATIVE", 1: "NEUTRAL", 2: "POSITIVE"}
classifier = pipeline("sentiment-analysis", model=model, tokenizer=tokenizer)

# Read JSON array of strings from stdin
texts = json.loads(sys.stdin.read())

# Run classification
results = classifier(texts)

# Sum probabilities for each label
totals = {"NEGATIVE": 0, "NEUTRAL": 0, "POSITIVE": 0}
for res in results:
    label_id = int(res["label"].split("_")[1]) if res["label"].startswith("LABEL_") else None
    label = id2label[label_id] if label_id is not None else res["label"].upper()
    totals[label] += res["score"]

# If positive & negative are nearly equal, return NEUTRAL
pos_total = totals["POSITIVE"]
neg_total = totals["NEGATIVE"]
tolerance = 0.05  # 5% leeway

if abs(pos_total - neg_total) <= tolerance:
    final_label = "NEUTRAL"
    final_score = 0.5
else:
    # Pick label with highest total probability
    final_label = max(totals, key=totals.get)
    final_score = totals[final_label] / sum(totals.values())

print(json.dumps({
    "label": final_label,
    "score": round(final_score, 4)
}))