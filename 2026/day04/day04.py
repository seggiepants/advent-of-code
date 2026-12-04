# Advent of Code Day 04.
# I was using an inferior pattern match trying to build one dynamically with recursion. I got into the millions of candidate patterns. :(
# I eventually looked on reddit and "borrowed" someone else's better idea. Thanks user: renn_limabelas

# Find a barcode pattern using the fewest characters.
# Progressively increase pattern length trying to find a pattern until a match is found.
# @param barcode: The barcode to pattern match on: roygbv are normal and ?'s are wildcard that matches any of those.
# @returns: The fewest number of instructions found or the barcode length if no match found.
def barcode_fewest_instructions(barcode):
    for i in range(1, len(barcode) + 1):
        if barcode_build_pattern(barcode, i):
            return i
    return len(barcode)

# Slide over barcode with a pattern of given length. Start with the first length characters
# and try to replace ?'s as you go. If you find two non-?'s that don't match the pattern failed.
# @param barcode: The barcode to try to make a pattern for.
# @param length: How long the pattern should be
# @returns: True if we could make a pattern.
def barcode_build_pattern(barcode, length):
    pattern = barcode[:length]
    for i in range(0, len(barcode), length):
        subset = barcode[i:i + length]
        for j in range(0, min(len(pattern), len(subset))):
            # Fill in question marks
            if pattern[j] == '?' and subset[j] != '?':
                pattern = pattern[:j] + subset[j] + pattern[j+1:]
            elif pattern[j] != '?' and subset[j] != '?' and pattern[j] != subset[j]:
                return False
    return True

# Part 1. Find the sum of fewest instructions for each of the given barcodes.
# @param barcodes: List of barcode strings.
# @returns: sum of fewest instructions for each barcode.
def part_01(barcodes):
    return sum(map(lambda barcode: barcode_fewest_instructions(barcode), barcodes))

# Part 2. Concatenate all of the barcodes into one large string and find a match for that.
# @param barcodes: List of barcode string.
# @returns: Length of the shortest pattern match of all of the barcodes glued together in order.
def part_02(barcodes):
    return barcode_fewest_instructions(''.join(barcodes))

if __name__ == '__main__':
    with open('input.txt', 'r', encoding='utf-8') as f:
        barcodes = f.read()
    barcodes = barcodes.strip().splitlines()
    
    print(f"Part 1: {part_01(barcodes)}")    
    print(f"Part 2: {part_02(barcodes)}")
