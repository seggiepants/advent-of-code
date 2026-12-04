from day04 import barcode_fewest_instructions

def test_fewest_rgbrgbrgbr():
    assert barcode_fewest_instructions('rgbrgbrgbr') == 3

def test_fewest_xrv():
    assert barcode_fewest_instructions('?rv') == 2

def test_fewest_oxxvxxxy():
    assert barcode_fewest_instructions('o??v???y') == 5

def test_fewest_xxbgxvxx():
    assert barcode_fewest_instructions('??bg?v??') == 4

def test_fewest_xxbxxxxx():
    assert barcode_fewest_instructions('??b?????') == 1

def test_fewest_xxx():
    assert barcode_fewest_instructions('???') == 1

def test_fewest_rroxxxgxgxrxxxxxxxgxxxyyxvxoxxxvbxgxxxyxxvxorxxxxrxoxxxxxxxxrxxvxr():
    assert barcode_fewest_instructions('rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r') == 16