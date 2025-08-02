import sys
import json
from transformers import pipeline
from collections import defaultdict

classifier = pipeline("sentiment-analysis")

# Read JSON array of strings from stdin
raw_input = sys.stdin.read()
texts = json.loads(raw_input)  # Expecting: ["string1", "string2", ...]

results = classifier(texts)

# Aggregate scores by label
label_scores = defaultdict(list)
for res in results:
    label_scores[res["label"]].append(res["score"])

# Compute average score per label
avg_scores = {label: sum(scores) / len(scores) for label, scores in label_scores.items()}

# Pick highest average score
final_label = max(avg_scores, key=avg_scores.get)
final_score = avg_scores[final_label]

print(json.dumps({
    "label": final_label,
    "score": round(final_score, 4)
}))