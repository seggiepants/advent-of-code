import io
from math import ceil

# I had to steal the function that figures out where the character will be for part 2. But otherwise this is mine.
# I am bad at this stuff I guess. I asked duck duck go what an inverse triangular function is. The AI gave me something
# on topic, but the results decided I meant inverse trigonometric functions which I didn't.

def parse(text):
    result = {}
    for row in text:
        key, value = row.split(':')
        key = key.strip()
        value = value.strip()
        result[key] = value
    return result

# "Upgraded" this so it would use string.IO as a sort of string builder.
# That may have worked well enough with maybe six less decimal places.
def part_1(seed, start, length):
    buffer = io.StringIO(seed)
    buffer.seek(0, io.SEEK_END)
    i = 1
    while buffer.tell() < start + length:
        buffer.seek(i - 1)
        prefix = buffer.read(i)
        buffer.seek(0, io.SEEK_END)
        buffer.write(prefix[::-1])
        i += 1
    buffer.seek(start - 1)
    result = buffer.read(length)
    buffer.close()
    return result

# stolen from user/YOM2_UB's solution
# I can tell I can't iterate in memory for the solution. Figured there must be some way to calculate each character.
# Sounds like this is an inverse-triangular-number from the comments. I don't know what that is. But I do know how to
# steal the solution to calculating the position. I will have to call this close enough.
# Better than the last two days at least.
def find_char(n, seed):
    while n > len(seed):
        n -= len(seed)
         # inv_tri = inverse of sum{1 --> n} = n(n+1)/2
        inv_tri = ceil( ((8*n + 1)**0.5 - 1)/2 )
        tri = inv_tri*(inv_tri+1)//2
        n = inv_tri + (tri - n)
    return seed[n-1]

# Get the letters with much later starting point
# Had to steal the function to get the character index.
def part_2(seed, start, length):
    start = start + 100000000000000
    return ''.join(find_char(i, seed) for i in range(start, start+length))

if __name__ == '__main__':
    with open('input.txt', 'r', encoding='utf-8') as f:
        text = f.read()
    text = text.strip().splitlines()
    data = parse(text)

    print(f"Part 1: {part_1(data['Seed'], int(data['Password start']), int(data['Password length']))}")
    print(f"Part 2: {part_2(data['Seed'], int(data['Password start']), int(data['Password length']))}")