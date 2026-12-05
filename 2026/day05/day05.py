import re

# I made it to the top 3464 finishers for the day.

def part_1(buttons, max_depth):
    previous = [] + list(map(lambda button: [button], buttons))
    all = [] + previous
    while len(all[-1]) < max_depth:
        next = []
        for combination in previous:
            for button in buttons:
                next.append(combination + [button])
        previous = next
        all = all + previous

    result = dict()
    for combination in all:
        display = '0'
        for element in combination:
            display = element(display)
        if not display.isnumeric():
            raise ValueError('Not a number: ' + str(display))
        result[int(display)] = True

    return set(result.keys())

def part_2(buttons, max_digits):
    previous = [] + list(map(lambda button: ['0', button], buttons))
    result = dict()
    while len(previous) > 0:
        next = []
        for combination in previous:
            display = combination[0]
            display = combination[1](display)
            
            if not display.isnumeric():
                raise ValueError('Not a number: ' + str(display))
            amount = int(display)
            if len(display) <= max_digits and not amount in result:
                result[int(display)] = True

                for button in buttons:
                    next.append([display, button])
        previous = next

    return set(result.keys())

def write_a(number):
    def fn(display):
        if display == '0':
            return str(number)
        return display + str(number)
    return fn

def times_a(number):
    def fn(display):
        amt = int(display)
        return str(amt * number)
    return fn

def divide_a(number):
    def fn(display):
        amt = int(display)
        return str(amt // number)
    return fn

def swap_ab(a, b):
    def fn(display):
        return display.replace(str(a), str(b))
    return fn

def to_octal():
    def fn(display):
        amt = int(display)
        return str(oct(amt))[2:]
    return fn

def backspace():
    def fn(display):
        next = display[:-1]
        if len(next) == 0:
            next = '0'
        return next
    return fn

def parse_definitions(definitions):
    pattern = r'\[(\d+|\*\d+|\/\d|\d+\-\>\d+|oct|bksp)\]'
    matches = re.findall(pattern, definitions)
    results = []
    for match in matches:
        if match.startswith('*'):
            amount = int(match[1:])
            results.append(times_a(amount))
        elif match.startswith('/'):
            amount = int(match[1:])
            results.append(divide_a(amount))
        elif match.find('->') != -1:
            parts = match.split('->')
            results.append(swap_ab(int(parts[0]), int(parts[1])))
        elif match == 'oct':
            results.append(to_octal())
        elif match == 'bksp':
            results.append(backspace())
        else:
            results.append(write_a(int(match)))
    return results

if __name__ == '__main__':
    with open('input.txt', 'r', encoding='utf-8') as f:
        definitions = f.read()
    definitions = definitions.strip().splitlines()
    definitions = ' '.join(definitions)
    buttons = parse_definitions(definitions)
    print(f"Part 1: {sum(part_1(buttons, 3))}")
    print(f"Part 2: {sum(part_2(buttons, 4))}")
