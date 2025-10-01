import unittest
from matrix_functions import MatrixFunctions

class TestMatrixFunctions(unittest.TestCase):
    
    def setUp(self):
        self.mf = MatrixFunctions()
    
    def test_find_max_of_two_positive(self):
        self.assertEqual(self.mf.find_max_of_two(5, 3), 5)
        self.assertEqual(self.mf.find_max_of_two(2, 8), 8)
    
    def test_find_max_of_two_negative(self):
        self.assertEqual(self.mf.find_max_of_two(-1, -5), -1)
        self.assertEqual(self.mf.find_max_of_two(-10, -3), -3)
    
    def test_find_max_of_two_equal(self):
        self.assertEqual(self.mf.find_max_of_two(7, 7), 7)
        self.assertEqual(self.mf.find_max_of_two(0, 0), 0)
    
    def test_sum_elements_2x2(self):
        matrix = [
            [1.0, 2.0],
            [3.0, 4.0]
        ]

        self.assertAlmostEqual(self.mf.sum_elements_with_index_sum_equal_max_column(matrix), 5.0)
    
    def test_sum_elements_3x3(self):
        matrix = [
            [1.0, 2.0, 3.0],
            [4.0, 5.0, 6.0],
            [7.0, 8.0, 9.0]
        ]

        self.assertAlmostEqual(self.mf.sum_elements_with_index_sum_equal_max_column(matrix), 15.0)
    
    def test_sum_elements_empty_matrix(self):
        self.assertEqual(self.mf.sum_elements_with_index_sum_equal_max_column([]), 0)
        self.assertEqual(self.mf.sum_elements_with_index_sum_equal_max_column([[]]), 0)
    
    def test_min_above_secondary_diagonal_2x2(self):
        matrix = [
            [5.0, 2.0],
            [1.0, 8.0]
        ]

        self.assertAlmostEqual(self.mf.min_above_secondary_diagonal(matrix), 1.0)
    
    def test_min_above_secondary_diagonal_3x3(self):
        matrix = [
            [10.0, 5.0, 3.0],
            [2.0, 8.0, 6.0],
            [1.0, 4.0, 9.0]
        ]
       
        self.assertAlmostEqual(self.mf.min_above_secondary_diagonal(matrix), 1.0)
    
    def test_min_above_secondary_diagonal_empty(self):
        self.assertIsNone(self.mf.min_above_secondary_diagonal([]))
        self.assertIsNone(self.mf.min_above_secondary_diagonal([[]]))

if __name__ == '__main__':
    unittest.main()

# coverage run -m unittest test_matrix_functions.py
# coverage report