# defence of HATAKE

チーム「かるだもんげーむす」が授業で作る、Unityの2Dゲームです。
GitHubが初めてでも作業できるように、使い方をまとめています。

- Unityのバージョン:**6000.3.29f1**(全員同じにする)
- Unityで開くフォルダ:`karudamon` の中の **`KarudamonGame`**

## まず覚える5つの約束

1. 作業を始める前に `git pull` する
2. **同じシーンを2人で同時に触らない**(触る前にチームに一声かける)
3. ファイルの移動・名前の変更・削除は、**Unityの中で**やる
4. `.meta` ファイルは消さない(Unityが使う名札。必ず一緒に送る)
5. 困ったら手を止めてチームに聞く。`git push --force` は使わない

## どこに何を入れるか

自分で作ったものは、全部 `KarudamonGame/Assets` の中に入れます。

| 入れるもの | 場所 |
|---|---|
| シーン(ゲームの画面) | `Assets/Scenes` |
| C#スクリプト | `Assets/Scripts` |
| プレハブ(使い回す部品。敵、弾など) | `Assets/Prefabs` |
| 画像 | `Assets/Images` |
| 音楽・効果音 | `Assets/Audio` |
| アニメーション | `Assets/Animations` |

フォルダがまだないときは、**1人が作って送り、ほかの人は `git pull` で受け取ります**。
(同じ名前のフォルダを別々に作ると、`.meta` がぶつかるため)

### 基本は触らないもの

| 場所 | 中身 |
|---|---|
| `Assets/Settings` | 2Dの描画などの設定 |
| `Packages` | 使っているUnityの追加機能の一覧 |
| `ProjectSettings` | ゲーム全体の設定。変えるときはUnityの画面から。変えたらチームに伝える |
| `.gitignore` | GitHubに送らないファイルの一覧 |

`Library` などのフォルダはGitHubにありませんが、Unityが各自のPCで自動で作るので問題ありません。

## 最初の1回だけやること

1. リポジトリを作った人に自分のGitHubのユーザー名を伝え、届いた招待を承認する
2. [Git](https://git-scm.com/downloads) と、Unity Hubで Unity **6000.3.29f1** を入れる
3. PowerShellを開き、置きたい場所へ移動してコピーする

   ```powershell
   cd "$HOME\Downloads"
   git clone https://github.com/884-Nosuke/karudamon.git
   cd karudamon
   ```

4. 自分の名前とメールを設定する(`" "` の中は書き換える)

   ```powershell
   git config user.name "自分のユーザー名"
   git config user.email "自分のnoreplyアドレス"
   git config pull.rebase false
   ```

   このリポジトリは公開なので、普段のメールアドレスを入れると誰でも見られる状態になります。
   [GitHubのメール設定](https://github.com/settings/emails)で「Keep my email addresses private」をオンにし、そこに出る `〜@users.noreply.github.com` を使ってください。

5. Unity Hubの **Add** で `KarudamonGame` フォルダを選んで開く(初回は数分かかる)

## 毎回の作業の流れ

コマンドは `karudamon` フォルダの中で打ちます。

### 1. 始める前:みんなの最新をもらう

Unityを閉じてから打ちます。

```powershell
git pull
```

### 2. Unityで作業して、Ctrl+Sで保存する

保存しただけでは、まだ自分のPCの中だけです。

### 3. 終わったら:送る

```powershell
git status
git add .
git commit -m "プレイヤーの移動を追加"
git pull --no-edit
git push
```

| コマンド | 意味 |
|---|---|
| `git status` | 何を変えたか見る。覚えのないファイルがあったら、送る前に確認する |
| `git add .` | 変えたものを全部、送る候補に入れる |
| `git commit -m "..."` | 自分のPCにセーブポイントを作る。`" "` にはやったことを書く |
| `git pull --no-edit` | 作業中にほかの人が送った分を取り込む |
| `git push` | GitHubに送る。ここで初めてチームに届く |

`git pull` でほかの人の変更が入ったときは、Unityで開いてエラーが出ないか確認してから `git push` してください。

## 困ったとき

**`git push` が `rejected` と出て断られた**
ほかの人が先に送っています。`git pull --no-edit` してから、もう一度 `git push` します。

**`git pull` で `CONFLICT` と出た**
同じファイルをほかの人も変えています。次のコマンドで pull する前の状態に戻し、どちらの変更を残すかチームで相談します。

```powershell
git merge --abort
```

**`git pull` で `would be overwritten` と出た**
コミットしていない変更があります。先に `git add .` と `git commit -m "..."` をしてから、もう一度 `git pull` します。

**`git push` で権限のエラー(403)が出た**
招待を承認したか、招待されたアカウントでログインしているかを確認します。

## 入れてはいけないもの

このリポジトリは公開されていて、誰でも見られます。

- パスワード、APIキー、個人情報
- 再配布が禁止されている素材(買った素材や、フリー素材でも規約を確認する)
- 100MBを超えるファイル(GitHubに送れない)
