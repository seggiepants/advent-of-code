def computeWalkDistance(program):
    distance = 0
    pattern = 'roygbv' * 3
    PATTERN_LEN = len('roybgv')
    offset = 1
    for char in program:
        pos = pattern.find(char, offset)
        step = (pos - offset + 1)
        distance += step
        offset += step
        if offset > PATTERN_LEN:
            offset -= PATTERN_LEN
    return distance

def maximizeWalkDistance(program):
    distance = 0
    current = 'r'
    pattern = 'roygbv' * 3
    PATTERN_LEN = len('roygbv')

    iterations = {
        'r': 0, 'o': 0, 'y': 0, 'g': 0, 'b': 0, 'v': 0,
    }
    for char in program:
        if char in iterations:
            iterations[char] = iterations[char] + 1

    distance = 0
    for i in range(len(program)):
        start = pattern.find(current, 0) + 1
        step = 0
        next = ''
        for target in 'roygbv':
            if iterations[target] > 0:
                next_index = pattern.find(target, start)
                next_step = next_index - start + 1
                if next_step > step:
                    step = next_step
                    next = target
        if step > 0:
            current = next
            distance += step
            iterations[current] = iterations[current] - 1
    return distance

with open("input.txt", "r", encoding="utf-8") as f:
    program = f.read()
program = program.strip()

# Part 1
print(computeWalkDistance(program))
# 3503 is too low. Problem was \n was subtracting 2. Added the .strip() to fix it.

# Part 2
print(maximizeWalkDistance(program))


