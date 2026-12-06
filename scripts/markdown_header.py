"""The YAML front matter of a single-file text in Documents/, shared by the
converters.  Uses only the standard library.

AGENTS.md ("Header of a single-file text") lists the fields.  A converter
knows only a few of them (title, author, source); the rest are written by
hand.  So write_markdown() keeps the front matter of the file it replaces,
and a converter's own fields are used only for a new file.

Values are written as double-quoted YAML strings; read_front_matter() reads
that form back (and unquoted values), which is all the repository uses.
"""
import os
import re

FRONT_MATTER = re.compile(r"\A---\n(.*?)\n---\n", re.S)


def quote(value):
    return '"' + str(value).replace("\\", "\\\\").replace('"', '\\"') + '"'


def front_matter(fields):
    """YAML front matter from (key, value) pairs, leaving out empty values."""
    lines = [f"{k}: {quote(v)}" for k, v in fields if v]
    return "---\n" + "\n".join(lines) + "\n---\n"


def split_front_matter(text):
    """(front matter block or "", the rest of the text)."""
    text = text.replace("\r\n", "\n")
    m = FRONT_MATTER.match(text)
    return (m.group(0), text[m.end():]) if m else ("", text)


def read_front_matter(text):
    """{key: value} from a text's front matter: one "key: value" per line."""
    block, _ = split_front_matter(text)
    fields = {}
    for line in block.split("\n")[1:-2]:
        m = re.match(r"(\w+):\s*(.*)$", line)
        if not m:
            continue
        value = m.group(2).strip()
        if len(value) >= 2 and value[0] == value[-1] == '"':
            value = re.sub(r'\\(["\\])', r"\1", value[1:-1])
        fields[m.group(1)] = value
    return fields


def fields_from_body(body, source):
    """Title and author read from a converted text's "# Title" and first
    "**Author**" line, with source.  For the PDF converters."""
    title = re.search(r"^# (.+)$", body, re.M)
    author = re.search(r"^\*\*(.+?)\*\*\s*$", body, re.M)
    return [("title", title and title.group(1).strip()),
            ("author", author and author.group(1).strip()), ("source", source)]


def relative_source(src, dst):
    """src as a path relative to the folder dst is written to, with "/"."""
    return os.path.relpath(src, os.path.dirname(os.path.abspath(dst))).replace(os.sep, "/")


def write_markdown(path, fields, body):
    """Write front matter and body to path.  If path already has front
    matter, keep that and ignore fields."""
    block = ""
    if os.path.exists(path):
        with open(path, encoding="utf-8") as f:
            block, _ = split_front_matter(f.read())
    block = block or front_matter(fields)
    with open(path, "w", encoding="utf-8", newline="\n") as f:
        f.write(block + "\n" + body.lstrip("\n"))
