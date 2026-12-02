sequence = "roygbv"
sequence_len = len(sequence)

def calculate_length(program):
    current_pos = 0
    result = 0
    
    for c in program:
        pos = sequence.index(c)
        if (pos == current_pos):
            result = result + sequence_len
        else:
            result = result + (pos - current_pos + sequence_len) % sequence_len
            current_pos = pos
            
    return result
    
    
print("PART I")
print("obbvb => " + str(calculate_length("obbvb")) + " (16)")
print("roygbv => " + str(calculate_length("roygbv")) + " (11)")
print("vbgyor => " + str(calculate_length("vbgyor")) + " (30)")
print("vvvvvv => " + str(calculate_length("vvvvvv")) + " (35)")

# Part II

# sequence of max distances 
sequence_ii = "rvbgyo"

def max_distance(program):
    result = 0
    last_c = "r"
    
    for c in sequence_ii:
        count = program.count(c)
        if (count > 0):
            length = (sequence.index(c) - sequence.index(last_c) + sequence_len) % sequence_len
            if (length == 0):
                length = sequence_len
            result = result + length + (count - 1) * sequence_len
            last_c = c
        print("after " + c + ": " + str(result))
        
    return result


print("PART II")
print("rybryb => " + str(max_distance("rybryb")) + " (32)")
print("vrvbvg => " + str(max_distance("vrvbvg")) + " (33)")
print("groovyyoyo => " + str(max_distance("groovyyoyo")) + " (55)")
print("roygbvroygbvroygbv => " + str(max_distance("roygbvroygbvroygbv")) + " (103)")
