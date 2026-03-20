
import requests
import json

base_url = "http://localhost:8080/api"

# 1. Login
login_data = {
    "email": "blondeau.mathis@orange.fr",
    "password": "Azerty@123"
}

print(f"Attempting login to {base_url}/auth/login...")
response = requests.post(f"{base_url}/auth/login", json=login_data)

if response.status_code != 200:
    print(f"Login failed: {response.status_code}")
    print(response.text)
    exit(1)

data = response.json()
token = data['data']['token']
print("Login successful! Token acquired.")

# 2. Get Users
headers = {
    "Authorization": f"Bearer {token}",
    "Content-Type": "application/json"
}

print(f"Attempting to fetch users from {base_url}/Users...")
response = requests.get(f"{base_url}/Users", headers=headers)

print(f"Fetch Users Status: {response.status_code}")
try:
    print(json.dumps(response.json(), indent=2))
except:
    print(response.text)

# 3. Try lowercase /users
print(f"Attempting to fetch users from {base_url}/users...")
response = requests.get(f"{base_url}/users", headers=headers)
print(f"Fetch /users Status: {response.status_code}")
