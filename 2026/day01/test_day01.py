import pandas as pd
from day01 import part_01, part_02

def test_three_most_common():
    df = pd.DataFrame([57, 57, 55, 57, 76, 78, 57, 45, 43, 78, 43, 76, 43, 78, 57, 45, 57, 76, 43, 43, 76])
    assert part_01(df) == 186276

def test_three_least_common():
    df = pd.DataFrame([57, 57, 55, 57, 76, 78, 57, 45, 43, 78, 43, 76, 43, 78, 57, 45, 57, 76, 43, 43, 76])
    assert part_02(df) == 193050
