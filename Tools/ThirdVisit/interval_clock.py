"""Associate CPU submissions with the interval that contained them, including fill and drain."""
def split_clock(rows):
    # Per request, (start, after, last submitted index at completion, end, interval).
    prev, last = 0., -1
    out = []
    for i, (_, _, batch, end, interval) in enumerate(rows):
        if not (max(last, i) <= batch < len(rows) and abs(end-prev-interval) < .0002):
            raise ValueError(('non-monotone readback', i, batch, end, prev, interval))
        active = range(last+1, batch+1)
        submit, cursor = 0., prev
        for j in active:
            start, after = rows[j][:2]
            if not cursor <= start <= after <= end:
                raise ValueError(('submission outside interval', i, j, cursor, start, after, end))
            submit += after-start
            cursor = after
        out.append((active, submit, interval-submit))
        prev, last = end, batch
    return out

def validate():
    r = [(1,2,2,8,8),(2,4,3,14,6),(5,6,3,17,3),(8,13,3,19,2)]
    assert [(list(a),s,w) for a,s,w in split_clock(r)] == [
        ([0,1,2],4,4), ([3],5,1), ([],0,3), ([],0,2)]
    for bad in [(7,13,3,19,2), (8,13,3,19,5)]:
        try:
            split_clock(r[:-1]+[bad])
        except ValueError:
            continue
        raise AssertionError(bad)
if __name__ == '__main__':
    validate()
