import re
import json

# Читаем лог-файл
with open('logs/apache_access.log', 'r', encoding='utf-8') as f:
    lines = f.readlines()

# Собираем уникальные IP
ip_pattern = re.compile(r'^(\S+)')
unique_ips = []
ip_to_token = {}

for line in lines:
    match = ip_pattern.match(line)
    if match:
        ip = match.group(1)
        if ip not in ip_to_token:
            ip_to_token[ip] = len(ip_to_token) + 1

# Создаем словарь токен -> IP
ip_map = {f"IP_{i}": ip for ip, i in ip_to_token.items()}

# Токенизируем лог (только в начале строки)
cleaned_lines = []
for line in lines:
    cleaned_line = line
    # Заменяем IP только если он в начале строки
    for ip, num in ip_to_token.items():
        if cleaned_line.startswith(ip):
            cleaned_line = ip_pattern.sub(f"IP_{num}", cleaned_line, count=1)
            break
    cleaned_lines.append(cleaned_line)

# Сохраняем словарь
with open('logs/ip_map.json', 'w', encoding='utf-8') as f:
    json.dump(ip_map, f, indent=2, ensure_ascii=False)

# Сохраняем очищенный лог
with open('logs/cleaned_access.log', 'w', encoding='utf-8') as f:
    f.writelines(cleaned_lines)

print(f"Токенизировано {len(ip_map)} уникальных IP")
print("Словарь сохранен в: logs/ip_map.json")
print("Очищенный лог сохранен в: logs/cleaned_access.log")