# Part 2 is not working. Tried adding inverse functions so a relative b can derive b relative a for example
# no joy. 

import re 

def parse(rows):
    re_fixed = r'(?P<name>\w+) is at (?P<x>\d+),(?P<y>\d+)'
    re_relative = r'(?P<name>\w+) is (?P<x>(\+|\-)?\d+),(?P<y>(\+|-)?\d+) from (?P<parent>\w+)'
    re_between = r'(?P<name>\w+) is between (?P<a>\w+) and (?P<b>\w+)'
    fixed = []
    relative = []
    between = []

    for row in rows:
        m = re.search(re_fixed, row)
        if m != None:
            name = m.group('name')
            x = int(m.group('x'))
            y = int(m.group('y'))
            fixed.append({'name': name, 'x': x, 'y': y})
            continue

        m = re.search(re_relative, row)
        if m != None:
            name = m.group('name')
            x = int(m.group('x'))
            y = int(m.group('y'))
            parent = m.group('parent')

            relative.append({'name': name, 'x': x, 'y': y, 'parent': parent})            
            continue

        m = re.search(re_between, row)
        if m != None:
            name = m.group('name')
            a = m.group('a')
            b = m.group('b')
            
            between.append({'name': name, 'a': a, 'b': b})
            continue

        if len(row.strip()) > 0:
            raise ValueError(f'Invalid row data: {row}')
        
    return {'fixed': fixed, 'relative': relative, 'between': between}
    

def normalize_points(data):
    # key is name value is tuple of x, y
    points = {}
    if 'fixed' in data:
        for row in data['fixed']:
            name = row['name']
            x = row['x']
            y = row['y']
            if name not in points.keys():
                points[name] = (x, y)
            else:
                raise ValueError(f'{name} is already in the data set')

    edits = 1
    while edits > 0: # ('SHOVEL' not in points or 'X' not in points) and edits > 0:
        edits = 0
        if 'relative' in data:
            for row in [row for row in data['relative'] if row['name'] not in points.keys() or row['parent'] not in points.keys()]:
                name = row['name']
                x = row['x']
                y = row['y']
                parent = row['parent']
                if parent in points.keys() and name not in points.keys():
                    px, py = points[parent]
                    points[name] = (x + px, y + py)
                    edits += 1
                
                if name in points.keys() and parent not in points.keys():
                    nx, ny = points[name]
                    points[parent] = (x -nx, y - ny)
                    edits += 1

        if 'between' in data:
            for row in [row for row in data['between'] if row['name'] not in points.keys() or row['a'] not in points.keys() or row['b'] not in points.keys()]:
                name = row['name']
                a = row['a']
                b = row['b']
                if a in points.keys() and b in points.keys():
                    ax, ay = points[a]
                    bx, by = points[b]
                    x = min(ax, bx) + (abs(bx - ax) / 2)
                    y = min(ay, by) + (abs(by - ay) / 2)
                    points[name] = (x, y)
                    edits += 1
                if name in points.keys() and b in points.keys() and a not in points.keys():
                    nx, ny = points[name]
                    bx, by = points[b]
                    # name - b = a
                    x = nx - bx
                    y = ny - by
                    points[a] = (x, y)
                    edits += 1
                if name in points.keys() and a in points.keys() and b not in points.keys():
                    nx, ny = points[name]
                    ax, ay = points[a]
                    # b = a + (a - name)
                    x = ax + (ax - nx)
                    y = ay + (ay - ny)
                    points[b] = (x, y)
                    edits += 1

    return points
    

if __name__ == '__main__':
    with open('input.txt', 'r', encoding='utf-8') as f:
        text = f.read()
    text = text.strip().splitlines()
    data = parse(text)

    points = normalize_points(data)
    print(f"Part 1: {points['SHOVEL']}")
    print(f"Part 2: {points['X']}")