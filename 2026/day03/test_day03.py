from day03 import part_01, part_02, check_rotated_square

def test_one_square():
    programs = ["""#...#
.....
.....
.....
#...#""",
""".#..#
.....
.....
.#..#
.....""",
""".....
.....
.##..
.##..
.....""",
"""#.###
.##.#
##.##
.#.#.
.##.#"""]
    for program in programs:
        assert part_01(program.splitlines()) == 1

def test_two_squares():
    programs = ["""#..#
.##.
.##.
#..#""",
"""#...#
.....
..#.#
.....
#.#.#""",
"""#...#..
.......
..#...#
.......
#...#..
.......
..#...#""",
""".##..
.##.#
.....
#.##.
..##."""]
    for program in programs:
        assert part_01(program.splitlines()) == 2

def test_five_squares():
    program = """#.#.#
.....
#.#.#
.....
#.#.#"""
    assert part_01(program.splitlines()) == 5

def test_thirty_squares():
    program = """#####
#####
#####
#####
#####
"""
    assert part_01(program.splitlines()) == 30

def test_check_rotated_square():
    # Rotated
    program = """.#...
....#
.....
#....
...#.
"""
    assert check_rotated_square(program.splitlines(), 1, 0, 3, 1) == True
    assert check_rotated_square(program.splitlines(), 0, 0, 2, 2) == False
    # Normal still works
    program = """#...#
.....
.....
.....
#...#"""
    assert check_rotated_square(program.splitlines(), 0, 0, 4, 0) == True

def test_rotated_one_square():
    programs = ["""#...#
.....
.....
.....
#...#""", """.#...
....#
.....
#....
...#.""", """..#..
.....
#...#
.....
..#..""", """....#..
.......
#......
.......
......#
.......
..#...."""]
    for program in programs:
            assert part_02(program.splitlines()) == 1

def test_rotated_six_squares():
    programs = ["""#..#..#
.......
.......
#..#..#
.......
.......
#..#..#""", """..#....
....#..
.#....#
...#...
#....#.
..#....
....#.."""]
    for program in programs:
        assert part_02(program.splitlines()) == 6

def test_rotated_five_squares():
    programs = ["""#.###
.##.#
##.##
.#.#.
.##.#"""]
    for program in programs:
        assert part_02(program.splitlines()) == 5
    
def test_rotated_onehundredninteysix_squares():
    programs = ["""#######
#######
#######
#######
#######
#######
#######"""]
    for program in programs:
        assert part_02(program.splitlines()) == 196