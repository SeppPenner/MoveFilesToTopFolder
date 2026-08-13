MoveFilesToTopFolder
====================================

MoveFilesToTopFolder is an example project to move all mp3 files from a directory to one top folder.

[![Build status](https://ci.appveyor.com/api/projects/status/dwd868ofr04o4b58?svg=true)](https://ci.appveyor.com/project/SeppPenner/movefilestotopfolder)
[![GitHub issues](https://img.shields.io/github/issues/SeppPenner/MoveFilesToTopFolder.svg)](https://github.com/SeppPenner/MoveFilesToTopFolder/issues)
[![GitHub forks](https://img.shields.io/github/forks/SeppPenner/MoveFilesToTopFolder.svg)](https://github.com/SeppPenner/MoveFilesToTopFolder/network)
[![GitHub stars](https://img.shields.io/github/stars/SeppPenner/MoveFilesToTopFolder.svg)](https://github.com/SeppPenner/MoveFilesToTopFolder/stargazers)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](https://raw.githubusercontent.com/SeppPenner/MoveFilesToTopFolder/master/License.txt)
[![Known Vulnerabilities](https://snyk.io/test/github/SeppPenner/MoveFilesToTopFolder/badge.svg)](https://snyk.io/test/github/SeppPenner/MoveFilesToTopFolder)
[![Blogger](https://img.shields.io/badge/Follow_me_on-blogger-orange)](https://franzhuber23.blogspot.de/)
[![Patreon](https://img.shields.io/badge/Patreon-F96854?logo=patreon&logoColor=white)](https://patreon.com/SeppPennerOpenSourceDevelopment)
[![PayPal](https://img.shields.io/badge/PayPal-00457C?logo=paypal&logoColor=white)](https://paypal.me/th070795)

Usage
--------------

```
MoveFilesToTopFolder.exe [sourceDirectory] [targetDirectory] [searchPattern]
```

The arguments are positional, an argument that is missing or empty falls back to its default:
`E:\Others` as source directory, `E:\Musik` as target directory and `*.mp3` as search pattern.

All matching files below the source directory are **moved**, not copied, into the target directory,
the folder structure below the source directory is not kept. If the target directory already holds a
file of that name, a counter is appended in front of the extension, so `Song.mp3` becomes
`Song (2).mp3`.

Change history
--------------

See the [Changelog](https://github.com/SeppPenner/MoveFilesToTopFolder/blob/master/Changelog.md).