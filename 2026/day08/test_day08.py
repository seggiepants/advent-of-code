from day08 import part_1, part_2

seed =  'abcde'
start = 60
length = 8

def test_part_1():
    assert part_1(seed, start, length) == 'dceacbed'

def test_part_2():
    assert part_2(seed, start, length) == 'edebcaac'
