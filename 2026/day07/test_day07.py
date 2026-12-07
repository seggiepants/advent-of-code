from day07 import parse, normalize_points

test_text = """A is at 10606,13707
B is +17,-161 from A
C is -91,+60 from D
E is at 10379,13888
G is +0,-0 from H
SHOVEL is between F and C
F is at 9960,13817
D is between E and B""".splitlines()
#X is at 13,42""".splitlines()

def test_parse():
    data = parse(test_text)
    print(data)
    assert 'fixed' in data
    assert 'relative' in data
    assert 'between' in data
    assert len(data['fixed']) == 3
    assert len(data['relative']) == 3
    assert len(data['between']) == 2

def test_part_1_and_2():
    data = parse(test_text)
    points = normalize_points(data)
    assert points['SHOVEL'][0] == 10185 and points['SHOVEL'][1] == 13797
    assert points['X'][0] == 13 and points['X'][1] == 42