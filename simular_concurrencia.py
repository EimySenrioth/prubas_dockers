# Script para simular concurrencia de login
# Requiere: Python 3.x y requests
import requests
import threading

LOGIN_URL = "http://localhost:5000/login"  # Cambia la URL según tu servicio
USERS = [
    {"Username": "user1", "Password": "pass1"},
    {"Username": "user2", "Password": "pass2"},
    {"Username": "user3", "Password": "pass3"},
    # Agrega más usuarios si lo deseas
]

RESULTS = []

def login(user):
    try:
        response = requests.post(LOGIN_URL, json=user)
        RESULTS.append((user["Username"], response.status_code, response.text))
    except Exception as e:
        RESULTS.append((user["Username"], "error", str(e)))

threads = []
for user in USERS:
    t = threading.Thread(target=login, args=(user,))
    t.start()
    threads.append(t)

for t in threads:
    t.join()

for result in RESULTS:
    print(result)
