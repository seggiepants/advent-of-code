from day02 import computeWalkDistance, maximizeWalkDistance

def test_compute_walk_distance_roygbv():
    assert computeWalkDistance('roygbv') == 11

def test_compute_walk_distance_vbgyor():
    assert computeWalkDistance('vbgyor') == 30

def test_compute_walk_distance_vvvvvv():
    assert computeWalkDistance('vvvvvv') == 35

def test_maximize_walk_distance_vrvbvg():
    assert maximizeWalkDistance("vrvbvg") == 33

def test_maximize_walk_distance_groovyyoyo():
    assert maximizeWalkDistance("groovyyoyo") == 55

def test_maximize_walk_distance_roygbvroygbvroygbv():
    assert maximizeWalkDistance("roygbvroygbvroygbv") == 103

