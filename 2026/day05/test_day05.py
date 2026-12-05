from day05 import parse_definitions, part_1, part_2

def test_part_1():
    definitions = '[9] [*9] [/2] [1->9] [oct] [bksp]'
    buttons = parse_definitions(definitions)
    expected = set([0, 1, 2, 4, 5, 8, 9, 11, 13, 36, 40, \
                    49, 81, 89, 99, 119, 121, 143, 729, 819, 891, 999])
    result = part_1(buttons, 3)
    assert expected == result
    assert sum(result) == 4268

def test_part_2():
    definitions = '[9] [*9] [/2] [1->9] [oct] [bksp]'
    buttons = parse_definitions(definitions)
    result = part_2(buttons, 4)
    assert sum(result) == 35332647