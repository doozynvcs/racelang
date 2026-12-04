# The Python function that main.race rewrites.
def isAnagram(s: str, t: str) -> bool:
  if len(s) != len(t):
    return False

  sb = s.lower().encode("ascii")
  tb = t.lower().encode("ascii")
  count = [0] * 26

  for a, b in zip(sb, tb):
    count[a - 97] += 1
    count[b - 97] -= 1

  return all(x == 0 for x in count)
