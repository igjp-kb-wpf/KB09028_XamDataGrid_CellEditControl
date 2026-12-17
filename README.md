# XamDataGrid – 特定のセルの値を見て編集可否を制御する方法

XamDataGrid で、同じレコードの別のセルの値を見て、特定のセルの編集可否を切り替えるサンプルです。

詳しい解説は、KB 記事「[XamDataGrid – 特定のセルの値を見て編集可否を制御する方法](https://kb.jp.infragistics.com/?p=9028)」を参照してください。

`EditModeStarting` イベントで、編集に入ろうとしたセルの列とレコード内の別のセルの値を調べ、条件に合えば `e.Cancel` を `true` にして編集モードに入れないようにしています。

## ポイント

- [MainWindow.xaml.cs](KB9028_WpfApp1/MainWindow.xaml.cs): `EditModeStarting` のハンドラーで、`ShippedDate` 列のセルを、`IsShipped` 列の値が `true` のときだけ編集不可にしています。
- [MainWindow.xaml](KB9028_WpfApp1/MainWindow.xaml): `XamDataGrid` の `EditModeStarting` にハンドラーを割り当てています。

## 実行方法

Visual Studio でソリューション `KB9028_WpfApp1.sln` を開いて実行してください。
ターゲットフレームワークは net6.0-windows で、NuGet パッケージ `Infragistics.WPF.DataGrids` 22.1.71 を使います。パッケージの復元には、Infragistics の NuGet フィードが必要です。
作成時点の版のまま保存してあります。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
