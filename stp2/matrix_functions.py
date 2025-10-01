class MatrixFunctions:
    
    @staticmethod
    def find_max_of_two(a, b):
        return a if a > b else b
    
    @staticmethod
    def sum_elements_with_index_sum_equal_max_column(A):
        if not A or not A[0]:
            return 0
            
        rows = len(A)
        cols = len(A[0])
        max_col_index = cols - 1 
        
        total_sum = 0.0
        for i in range(rows):
            for j in range(cols):
                if i + j == max_col_index:
                    total_sum += A[i][j]
        
        return total_sum
    
    @staticmethod
    def min_above_secondary_diagonal(A):
        if not A or not A[0]:
            return None
            
        n = len(A)
        min_value = float('inf')
        
        for i in range(n):
            for j in range(n):
                if i + j <= n - 1:
                    if A[i][j] < min_value:
                        min_value = A[i][j]
        
        return min_value