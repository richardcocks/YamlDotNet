import json, glob

data = {}
for f in glob.glob('results/*/*/results/*brief.json'):
    parts = f.replace('\\', '/').split('/')
    ver, tfm = parts[1], parts[2]
    d = json.load(open(f))
    for b in d['Benchmarks']:
        name = b['Method']
        mean = b['Statistics']['Mean']  # ns
        err = b['Statistics']['StandardError']
        mem = b.get('Memory') or {}
        alloc = mem.get('BytesAllocatedPerOperation', 0)
        data[(name, tfm, ver)] = (mean, err, alloc)

benches = ['Scan_1k', 'Scan_100k', 'Scan_Saltern758k',
           'Deserialize_1k', 'Deserialize_100k', 'Deserialize_Saltern758k']
tfms = ['net472', 'net8.0', 'net10.0', 'net11.0']


def fmt(ns):
    if ns < 1e3:
        return f'{ns:.0f} ns'
    if ns < 1e6:
        return f'{ns/1e3:.1f} us'
    return f'{ns/1e6:.2f} ms'


for b in benches:
    print(f'== {b}')
    print(f'{"tfm":9} {"base":>12} {"opt":>12} {"delta":>8} {"se_b%":>6} {"se_o%":>6} {"allocKB_base":>13} {"allocKB_opt":>12}')
    for t in tfms:
        if (b, t, 'base') not in data:
            print(f'{t:9} MISSING')
            continue
        bm, be, ba = data[(b, t, 'base')]
        om, oe, oa = data[(b, t, 'opt')]
        print(f'{t:9} {fmt(bm):>12} {fmt(om):>12} {100*(om-bm)/bm:7.1f}% {100*be/bm:5.2f}% {100*oe/om:5.2f}% {ba/1024:13,.1f} {oa/1024:12,.1f}')
    print()
