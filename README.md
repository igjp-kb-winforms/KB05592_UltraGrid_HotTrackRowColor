# UltraGrid マウスホバー時の行の背景色を行の背景色よりも優先させる

UltraGrid で、マウスホバー時の行の背景色を、行自体の背景色よりも優先して表示するサンプルです。
`UltraGridRow.Appearance` の設定は、`HotTrackRowAppearance` よりも常に優先されます。そのため、`HotTrackRowCellAppearance.BackColor` を使って、ホバー時の色を指定しています。

## ポイント

- [Form1.cs](UltraGrid_RowColor/Form1.cs): `DisplayLayout.Override.HotTrackRowCellAppearance.BackColor` に `Color.Yellow` を指定し、`ultraGrid1_InitializeRow` で 2 行目と 5 行目の `Appearance.BackColor` を `Color.Red` にしています。

詳しい解説は、KB 記事「[UltraGrid マウスホバー時の行の背景色を行の背景色よりも優先させる](https://kb.jp.infragistics.com/?p=5592)」を参照してください。

## 実行方法

Visual Studio でソリューション `UltraGrid_RowColor.sln` を開いて実行してください。
ターゲットフレームワークは .NET Framework 4.8 で、Infragistics Windows Forms の 20.1 (`Infragistics4.*.v20.1`) を参照します。Infragistics 製品のライセンスと、該当バージョンのアセンブリが必要です。
このサンプルは、作成時点の版のまま保存しています。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
