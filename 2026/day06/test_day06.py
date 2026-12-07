from day06 import populate_grid, parse_data, part_1, part_2

def test_parse_data():
    result = parse_data(['6-9,8', '3-1'])
    assert 6 in result
    assert result[6] == [8, 9]
    assert 3 in result
    assert result[3] == [1]
    assert 42 not in result

def test_part_1():
    data = ['7-8', '6-9,8', '1-4,6', '5-7,6,2', '9-2,4', '3-1', '8-3']
    data = parse_data(data)
    grid = populate_grid(data)
    assert part_1(grid) == 6

def test_part_2():
    data = ['7-8', '6-9,8', '1-4,6', '5-7,6,2', '9-2,4', '3-1', '8-3']
    data = parse_data(data)
    grid = populate_grid(data)
    assert part_2(grid, [(11, 20), (10, 22), (12, 20)], 7) == (12, 22)
