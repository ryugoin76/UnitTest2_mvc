#!/bin/bash

# 事前にGitHub 上で新しいリポジトリ作成が必要
# 1. GitHub にログイン
# - https://github.com にアクセス
# - アカウント（例：ryugoin76）でログイン
# 2. 右上の「＋」メニューから「New repository」を選択
# - 画面右上の「＋」アイコンをクリック
# - 「New repository」を選択
# 3. リポジトリ情報を入力
# 　Repository name　：UnitTest2_mvc（←この名前が重要）
# 　Initialize with README　：チェックしない
# 4. 「Create repository」ボタンをクリック

cd "$(dirname "$0")"

git init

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

git add .
git commit -m "Initial commit for UnitTest2_mvc solution"

repoUrl="https://github.com/ryugoin76/UnitTest2_mvc.git"

# 既存の origin を上書き
git remote set-url origin "$repoUrl" 2>/dev/null || git remote add origin "$repoUrl"

git branch -M main
git push -u origin main

echo "UnitTest2_mvc solution pushed to GitHub."
