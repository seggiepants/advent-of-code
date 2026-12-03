import pandas as pd
from pathlib import Path
from functools import reduce

def part_01(dataset):
    top_three = dataset[0].value_counts()[0:3]
    return reduce(lambda total, current: total * current, top_three._get_axis(0))

def part_02(dataset):
    bottom_three = dataset[0].value_counts()[-3:]
    return reduce(lambda total, current: total * current, bottom_three._get_axis(0))

if __name__ == "__main__":
    root = Path(__file__).parent.absolute()

    # read the contents of a csv file
    dataset = pd.read_csv(Path.joinpath(root, "input.csv"), header=None)

    # part 1
    
    print(f'Total: {part_01(dataset)}')

    # part 2
    bottom_three = dataset[0].value_counts()[-3:]
    print(f'Total: {part_02(dataset)}')