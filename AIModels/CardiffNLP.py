import sys
import json
from transformers import AutoTokenizer, AutoModelForSequenceClassification, pipeline

# Model with 3 classes: NEGATIVE, NEUTRAL, POSITIVE
model_name = "cardiffnlp/twitter-roberta-base-sentiment"

# Load model & tokenizer
tokenizer = AutoTokenizer.from_pretrained(model_name)
model = AutoModelForSequenceClassification.from_pretrained(model_name)

# Create sentiment-analysis pipeline
classifier = pipeline("sentiment-analysis", model=model, tokenizer=tokenizer)

# Read the text from the command line argument
text = sys.argv[1]

# Run the classifier
result = classifier(text)[0]

# Output as JSON
print(json.dumps({
    "label": result["label"].upper(),
    "score": float(result["score"])
}))