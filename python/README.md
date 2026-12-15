Card Validator API
============

Card Validator is a credit card number validator API: it checks whether a card number is valid, identifies the card brand, and flags risk. It runs the Luhn checksum, detects the scheme (Visa, Mastercard, Amex and more), returns the PCI-safe BIN and last 4 digits, checks an optional expiry date, flags known processor test cards, and returns a composite risk score. Paid plans add the issuing bank, issuing country, debit or credit, and prepaid, commercial and card-level flags.


[![PyPI version](https://img.shields.io/pypi/v/apiverve-cardvalidator.svg)](https://pypi.org/project/apiverve-cardvalidator/)

This is a Python wrapper for the [Card Validator API](https://apiverve.com/marketplace/cardvalidator?utm_source=pypi&utm_medium=referral&utm_content=readme)

---

## Installation

Using `pip`:

```bash
pip install apiverve-cardvalidator
```

Using `pip3`:

```bash
pip3 install apiverve-cardvalidator
```

---

## Configuration

Before using the Card Validator API client, you have to setup your account and obtain your API Key.
You can get it by signing up at [https://apiverve.com](https://apiverve.com?utm_source=pypi&utm_medium=referral&utm_content=readme)

---

## Quick Start

Here's a simple example to get you started quickly:

```python
from apiverve_cardvalidator.apiClient import CardvalidatorAPIClient

# Initialize the client with your APIVerve API key
api = CardvalidatorAPIClient("[YOUR_API_KEY]")

query = {
    "number": "4900264223817524",
    "expiry": "12/2030"
}

try:
    # Make the API call
    result = api.execute(query)

    # Print the result
    print(result)
except Exception as e:
    print(f"Error: {e}")
```

---

## Usage

The Card Validator API documentation is found here: [https://docs.apiverve.com/ref/cardvalidator](https://docs.apiverve.com/ref/cardvalidator?utm_source=pypi&utm_medium=referral&utm_content=readme).
You can find parameters, example responses, and status codes documented here.

### Setup

```python
# Import the client module
from apiverve_cardvalidator.apiClient import CardvalidatorAPIClient

# Initialize the client with your APIVerve API key
api = CardvalidatorAPIClient("[YOUR_API_KEY]")
```

---

## Perform Request

Using the API client, you can perform requests to the API.

###### Define Query

```python
query = {
    "number": "4900264223817524",
    "expiry": "12/2030"
}
```

###### Simple Request

```python
# Make a request to the API
result = api.execute(query)

# Print the result
print(result)
```

###### Example Response

```json
{
  "status": "ok",
  "error": null,
  "data": {
    "card": {
      "niceType": "Visa",
      "type": "visa",
      "patterns": [
        4
      ],
      "gaps": [
        4,
        8,
        12
      ],
      "lengths": [
        16,
        18,
        19
      ],
      "code": {
        "name": "CVV",
        "size": 3
      },
      "matchStrength": 1
    },
    "brand": "Visa",
    "cardNumber": "************7524",
    "bin": "490026",
    "last4": "7524",
    "isValid": true,
    "isPotentiallyValid": true,
    "isTestCard": false,
    "riskScore": 0,
    "riskLevel": "low",
    "issuerName": "BC CARD CO., LTD.",
    "issuerCountry": "INDIA",
    "issuerCountryCode": "IN",
    "cardType": "CREDIT",
    "isPrepaid": false,
    "isCommercial": false,
    "level": "INFINITE",
    "expiryValid": null,
    "expired": null
  }
}
```

---

## Error Handling

The API client provides comprehensive error handling through the `CardvalidatorAPIClientError` exception. Here are some examples:

### Basic Error Handling

```python
from apiverve_cardvalidator.apiClient import CardvalidatorAPIClient, CardvalidatorAPIClientError

api = CardvalidatorAPIClient("[YOUR_API_KEY]")

query = {
    "number": "4900264223817524",
    "expiry": "12/2030"
}

try:
    result = api.execute(query)
    print("Success!")
    print(result)
except CardvalidatorAPIClientError as e:
    print(f"API Error: {e.message}")
    if e.status_code:
        print(f"Status Code: {e.status_code}")
    if e.response:
        print(f"Response: {e.response}")
```

### Handling Specific Error Types

```python
from apiverve_cardvalidator.apiClient import CardvalidatorAPIClient, CardvalidatorAPIClientError

api = CardvalidatorAPIClient("[YOUR_API_KEY]")

query = {
    "number": "4900264223817524",
    "expiry": "12/2030"
}

try:
    result = api.execute(query)

    # Check for successful response
    if result.get('status') == 'success':
        print("Request successful!")
        print(result.get('data'))
    else:
        print(f"API returned an error: {result.get('error')}")

except CardvalidatorAPIClientError as e:
    # Handle API client errors
    if e.status_code == 401:
        print("Unauthorized: Invalid API key")
    elif e.status_code == 429:
        print("Rate limit exceeded")
    elif e.status_code >= 500:
        print("Server error - please try again later")
    else:
        print(f"API error: {e.message}")
except Exception as e:
    # Handle unexpected errors
    print(f"Unexpected error: {str(e)}")
```

### Using Context Manager (Recommended)

The client supports the context manager protocol for automatic resource cleanup:

```python
from apiverve_cardvalidator.apiClient import CardvalidatorAPIClient, CardvalidatorAPIClientError

query = {
    "number": "4900264223817524",
    "expiry": "12/2030"
}

# Using context manager ensures proper cleanup
with CardvalidatorAPIClient("[YOUR_API_KEY]") as api:
    try:
        result = api.execute(query)
        print(result)
    except CardvalidatorAPIClientError as e:
        print(f"Error: {e.message}")
# Session is automatically closed here
```

---

## Advanced Features

### Debug Mode

Enable debug logging to see detailed request and response information:

```python
from apiverve_cardvalidator.apiClient import CardvalidatorAPIClient

# Enable debug mode
api = CardvalidatorAPIClient("[YOUR_API_KEY]", debug=True)

query = {
    "number": "4900264223817524",
    "expiry": "12/2030"
}

# Debug information will be printed to console
result = api.execute(query)
```

### Manual Session Management

If you need to manually manage the session lifecycle:

```python
from apiverve_cardvalidator.apiClient import CardvalidatorAPIClient

api = CardvalidatorAPIClient("[YOUR_API_KEY]")

query = {
    "number": "4900264223817524",
    "expiry": "12/2030"
}

try:
    result = api.execute(query)
    print(result)
finally:
    # Manually close the session when done
    api.close()
```

---

## Customer Support

Need any assistance? [Get in touch with Customer Support](https://apiverve.com/contact?utm_source=pypi&utm_medium=referral&utm_content=readme).

---

## Updates
Stay up to date by following [@apiverveHQ](https://twitter.com/apiverveHQ) on Twitter.

---

## Legal

All usage of the APIVerve website, API, and services is subject to the [APIVerve Terms of Service](https://apiverve.com/terms?utm_source=pypi&utm_medium=referral&utm_content=readme) and all legal documents and agreements.

---

## License
Licensed under the MIT License (MIT)

Copyright (&copy;) 2026 APIVerve, and EvlarSoft LLC

Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the "Software"), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
