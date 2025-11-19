#!/bin/bash

# このスクリプトがある UnitTest2_mvc フォルダへ移動
cd "$(dirname "$0")"

# Git 初期化
git init

# .gitignore がなければ作成（Visual Studio 用）
if [ ! -f .gitignore ]; then
  echo "Creating .gitignore for Visual Studio..."
  cat <<EOF > .gitignore
bin/
obj/
.vs/
*.user
*.suo
*.cache
*.log
TestResults/
EOF
fi

# ステージングとコミット
git add .
git commit -m "Initial commit for UnitTest2_mvc solution"

# GitHub リポジトリ URL を直接指定
repoUrl="https://github.com/ryugoin76/UnitTest2_mvc.git"

# リモート追加とプッシュ
git remote add origin "$repoUrl"
git branch -M main
git push -u origin main

echo "UnitTest2_mvc solution pushed to GitHub."
