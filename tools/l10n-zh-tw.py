"""Writes the Traditional Chinese (Taiwan) catalogs from the Simplified Chinese ones with OpenCC
(s2twp: the characters and the terms of Taiwan, such as 軟體 and 檔案), and turns the quotes “” ‘’
into 「」 『』. Only the translations change; the English texts and the comments stay as they are.

s2twp uses the words of Taiwanese programmers, which are wrong in an engineering text: it writes
引數 for 参数, 型別 for 类型, 專案 for 项目 and 連線 for 连接. So before OpenCC the script protects
the words in PROTECTED, and they get only the characters of Taiwan (參數, 類型, 項目, 連接). It
looks at the English text of each entry to decide: 参数 becomes 引數 when the English says
"argument", and 项目 becomes 專案 when the English says "project".

By default the script fills only the entries of locales/zh-TW/*.po that are empty, so that the
corrections a reviewer made by hand stay; a catalog that zh-TW doesn't have yet is converted whole.
With --all it converts every catalog whole, and also the glossary (glossary.zh-TW.tsv). With
--refresh it converts again every entry that is still what an earlier version of the script wrote
(plain s2twp), and it leaves alone the entries that a reviewer changed; use it after a change to
PROTECTED. The User Guide and the tutorials have their catalogs in the same layout
(locales/zh-CN and locales/zh-TW), so their locales folders can be passed too.

    pip install opencc
    python tools/l10n-zh-tw.py [--all | --refresh] <locales folder> [<locales folder> ...]

Run it after "merge", once the zh-CN catalogs have the new texts. The DWSIM private repository
keeps the catalogs of the classic interface and of the Plus extensions in its own locales folder:
pass both folders.
"""
import os
import re
import sys

import opencc

sys.stdout.reconfigure(encoding='utf-8')
CC = opencc.OpenCC('s2twp')
CHARS = opencc.OpenCC('s2tw')
QUOTES = str.maketrans({'“': '「', '”': '」', '‘': '『', '’': '』'})
CODE = re.compile(r'`[^`\s][^`]*`|\bpython|\bscripts?\b|\bc#|\bcode\b|\.net\b|\bcallback|\bdef\b', re.I)


def always(en):
    return True


# Simplified words that keep only the characters of Taiwan, and when (from the English text).
PROTECTED = [
    ('高级醇', always),                                                   # higher alcohols, not 高階醇
    ('参数', lambda en: not re.search(r'\bargument', en, re.I)),          # parameter, not 引數
    ('类型', always),                                                     # type, not 型別
    ('项目', lambda en: not re.search(r'project', en, re.I)),            # item, not 專案
    ('实例', always),                                                     # example, not 例項
    ('函数', lambda en: not CODE.search(en)),                            # function of maths, not 函式
    ('循环', lambda en: not CODE.search(en)),                            # recycle, not 迴圈
    ('交互', lambda en: re.search(r'interaction', en, re.I) and not re.search(r'interactiv', en, re.I)),
    ('设备', lambda en: not re.search(r'device|hardware', en, re.I)),    # equipment, not 裝置
    ('连接', always),                          # connection, not 連線 (連接 also serves for a network)
    ('程序', lambda en: re.search(r'procedure', en, re.I) and not re.search(r'program|software|script|routine', en, re.I)),
    ('文件', lambda en: re.search(r'document', en, re.I) and not re.search(r'\bfiles?\b', en, re.I)),
]


def conv(text, en=''):
    keep = [w for w, when in PROTECTED if w in text and when(en)]
    for n, w in enumerate(keep):
        text = text.replace(w, chr(0xE000 + n))
    text = CC.convert(text)
    for n, w in enumerate(keep):
        text = text.replace(chr(0xE000 + n), CHARS.convert(w))
    return text.translate(QUOTES)


def plain(text):
    """What the script wrote before PROTECTED: s2twp and the quotes."""
    return CC.convert(text).translate(QUOTES)


def read(path):
    raw = open(path, 'rb').read()
    text = raw.decode('utf-8-sig')
    return text, raw.startswith(b'\xef\xbb\xbf'), ('\r\n' if '\r\n' in text else '\n')


def write(path, text, bom, nl):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    open(path, 'wb').write((b'\xef\xbb\xbf' if bom else b'') + text.replace('\n', nl).encode('utf-8'))


def convert_msgstr(lines, fn):
    """The msgstr lines of an entry, with fn applied to the text inside the quotes, line by line."""
    out, inside = [], False
    for line in lines:
        if line.startswith('msgstr'):
            inside = True
        elif not line.startswith('"'):
            inside = False
        if inside and '"' in line:
            head, rest = line.split('"', 1)
            line = head + '"' + fn(rest)
        out.append(line)
    return out


def split(text):
    """The entries of a catalog: blocks separated by blank lines."""
    return text.replace('\r\n', '\n').split('\n\n')


def fields(block, wanted):
    """The lines of the fields named in wanted (msgctxt, msgid, msgid_plural), as they are written."""
    parts, current = [], None
    for line in block.split('\n'):
        m = re.match(r'^(msgctxt|msgid_plural|msgid|msgstr(?:\[\d+\])?) ', line)
        if m:
            current = m.group(1)
        elif not line.startswith('"'):
            current = None
        if current in wanted:
            parts.append(line)
    return parts


def key(block):
    """msgctxt, msgid and msgid_plural of an entry, as they are written."""
    return '\n'.join(fields(block, ('msgctxt', 'msgid', 'msgid_plural')))


def english(block):
    """The English text of an entry: msgid and msgid_plural."""
    return ''.join(line.split('"', 1)[1][:-1] for line in fields(block, ('msgid', 'msgid_plural')) if '"' in line)


def msgstr_part(block):
    """The lines of an entry before its translation, and the lines of the translation."""
    lines = block.split('\n')
    for i, line in enumerate(lines):
        if line.startswith('msgstr'):
            return lines[:i], lines[i:]
    return lines, []


def joined(msgstr_lines):
    """The text of a translation, with the lines joined; each msgstr[n] of a plural starts with |."""
    out = []
    for line in msgstr_lines:
        if line.startswith('msgstr'):
            out.append('|')
        if '"' in line:
            out.append(line.split('"', 1)[1][:-1])
    return ''.join(out)


def is_empty(msgstr_lines):
    texts = re.findall(r'"((?:[^"\\]|\\.)*)"', '\n'.join(msgstr_lines))
    return not any(texts)


def whole(src, dst):
    text, bom, nl = read(src)
    blocks = []
    for block in split(text):
        head, tail = msgstr_part(block)
        en = english(block)
        blocks.append('\n'.join(head + convert_msgstr(tail, lambda s: conv(s, en))))
    result = '\n\n'.join(blocks).replace('Language: zh-CN\\n', 'Language: zh-TW\\n')
    write(dst, result, bom, nl)
    return len(blocks)


def sources(src):
    """The translations of the zh-CN catalog, by key."""
    source = {}
    text, _, _ = read(src)
    for block in split(text):
        if block.lstrip().startswith('#~'):
            continue
        head, tail = msgstr_part(block)
        if tail and not is_empty(tail) and key(block):
            source[key(block)] = tail
    return source


def fill(src, dst):
    source = sources(src)
    text, bom, nl = read(dst)
    blocks, filled = split(text), 0
    for n, block in enumerate(blocks):
        if block.lstrip().startswith('#~'):
            continue
        head, tail = msgstr_part(block)
        k = key(block)
        if not tail or not is_empty(tail) or k not in source or k == 'msgid ""':
            continue
        if re.search(r'^#,.*\bfuzzy\b', block, re.M):
            continue
        en = english(block)
        blocks[n] = '\n'.join(head + convert_msgstr(source[k], lambda s: conv(s, en)))
        filled += 1
    write(dst, '\n\n'.join(blocks), bom, nl)
    return filled


def refresh(src, dst):
    """Converts again the entries that are still plain s2twp; returns (changed, left as they are)."""
    source = sources(src)
    text, bom, nl = read(dst)
    blocks, changed, kept = split(text), 0, 0
    for n, block in enumerate(blocks):
        if block.lstrip().startswith('#~'):
            continue
        head, tail = msgstr_part(block)
        k = key(block)
        if not tail or is_empty(tail) or k not in source or k == 'msgid ""':
            continue
        # The entry may wrap its lines elsewhere than the zh-CN one, so the texts are compared joined.
        now = joined(tail)
        if now != joined(convert_msgstr(source[k], plain)) and now != plain(joined(source[k])):
            kept += 1
            continue
        en = english(block)
        new = '\n'.join(head + convert_msgstr(source[k], lambda s: conv(s, en)))
        if new != block:
            blocks[n] = new
            changed += 1
    write(dst, '\n\n'.join(blocks), bom, nl)
    return changed, kept


def glossary(src, dst):
    text, bom, nl = read(src)
    out = []
    for line in text.replace('\r\n', '\n').split('\n'):
        if line.startswith('#'):
            line = line.replace('Simplified Chinese', 'Traditional Chinese (Taiwan)')
            line = line.replace('The first translation was made with a language model',
                                'It was converted from the Simplified Chinese glossary with OpenCC')
        elif line == 'en\tzh-CN\tnote':
            line = 'en\tzh-TW\tnote'
        else:
            parts = line.split('\t')
            if len(parts) >= 2:
                parts[1] = conv(parts[1], parts[0])
            line = '\t'.join(parts)
        out.append(line)
    write(dst, '\n'.join(out), bom, nl)


def main(args):
    everything, again = '--all' in args, '--refresh' in args
    folders = [a for a in args if a not in ('--all', '--refresh')]
    if not folders or (everything and again):
        print(__doc__)
        return 1
    for root in folders:
        src_dir, dst_dir = os.path.join(root, 'zh-CN'), os.path.join(root, 'zh-TW')
        for name in sorted(os.listdir(src_dir)):
            if not name.endswith('.po'):
                continue
            src, dst = os.path.join(src_dir, name), os.path.join(dst_dir, name)
            if everything or not os.path.exists(dst):
                print('%s: converted whole (%d entries)' % (dst, whole(src, dst)))
            elif again:
                print('%s: %d entries converted again, %d changed by hand left as they are' % ((dst,) + refresh(src, dst)))
            else:
                print('%s: %d empty entries filled' % (dst, fill(src, dst)))
        g = os.path.join(root, 'glossary.zh-CN.tsv')
        if (everything or again) and os.path.exists(g):
            glossary(g, os.path.join(root, 'glossary.zh-TW.tsv'))
            print(os.path.join(root, 'glossary.zh-TW.tsv') + ': converted')
    return 0


if __name__ == '__main__':
    sys.exit(main(sys.argv[1:]))
