# C#で変数を含むデータを格納する

## 学習の内容

* 共通データ型(`string`,`int`,`decimal`,`bool`,`char`)のリテラル値を作成

* 変数の宣言して初期化

* 変数に値を代入し、取り出す

* `var`を使って型を暗黙的な型指定をする(値から型を推論させる)

## リテラル値を使う

* `リテラル`とはコードに直接書き込まれた不変の値のこと  
`Console.WriteLine("Hello")`のとき`"Hello"`がリテラルである。

| データ型 | 用途 | 例 |
|---|---|---|
| `string` | テキスト | `"Hello"`、`"John"`、`"Shimokitazawa"` |
| `char` | 1文字だけ | `'a'`、`'Z'`、`'1'` |
| `int` | 整数（小数点なし） | `42`、`-5`、`1000` |
| `decimal` | 小数のある数 | `3.14m`、`99.99m`、`-0.5m` |
| `bool` | 真（true）か偽（false） | `true`、`false` |

>[!CAUTION]
原文では`decimal`の例を`3.14`のように書いているが、C#では小数点付きの数をそのまま書くと、`double`型になる `decimal`のリテラルにするには`m`(又は`M`)を付けて表記する。


### いろいろなリテラルを使う
コードにリテラルを書くとC#はその書き方から型を判断する。

```csharp
Console.WriteLine("Hello");        // string リテラル:ダブルクォーテーションで囲む
Console.WriteLine('H');            // char リテラル:シングルクォーテーションで1文字だけ囲む
Console.WriteLine(42);             // int リテラル:数字だけ
Console.WriteLine(3.14);           // 小数のリテラル:小数点が必要（このままだと double 型）
Console.WriteLine(true);           // bool リテラル:true か false
```

```output
Hello
H
42
3.14
True
```


### Why is it important?

C#はデータ型によって値の扱い方を変える。文字列の`"42"`はテキストなので計算には使えないが、整数の`42`なら計算に使うことができる。

```csharp
Console.WriteLine("800" + "10");  //文字列の連結 :"80010"
Console.WriteLine(800 + 10);    //計算 :810
```

型の違いを理解しておくと、最初から正しくコードを記述できるようになる


## 変数を宣言して代入する
変数とは値を入れておくものである。リテラルと違い、変数の中身をプログラムの実行中に変えることができる。

### 変数を宣言する
変数を宣言するには、データ型と名前を書く。→ **宣言**

```csharp
string name;
```
これによって、文字列だけど入れられる`name`という変数ができる。  
一度ある型宣言した変数は他の型の値Eを入れることはできない。

### 値を代入する
変数に値を入れるには、代入演算子`=`を使う。

```csharp
string name;
name = "John";
```
代入は`右`から`左`へ流れる。 (右側の値(`"Alice"`)が左側の変数(`name`)にしまわれる)
宣言と代入は1行にまとめて書ける。

```csharp
string name = "John";
int age = 25;
decimal temperture = 810.0m 
bool isRaining = true;
```

### 変数を使う
値を入れた変数はリテラルを書ける場所ならどこでも使うことができる。
```csharp
string greeting = "Hello";
Console.WriteLine(greeting);  // Output : Hello

int messageCount = 5;
Console.WriteLine(messageCount + 1); // Output : 6
```
### 変数の名前の付け方

* **キャメルケースを使う** : 最初は小文字で始め、2つ目以降の単語の先頭を大文字にする

* **中身が分かる名前にする** : 何が入ってるか一目で分かるようにする

* **省略せずに単語をそのまま使う**


## varキーワードを使う
C#にはデータ型を省略した書き方がある。 : `var`キーワード  
型をコンパイラに判断させることができる。

### varキーワードを使う
`var`で宣言した変数に値を代入するとC#はその値から自動で型を決定する

```csharp
var name = "Alice";  //文字列なので name は string

var age = 24;  //整数なので age は int

var price = 143.000m  //小数点付きの数なので price は double
```

### When is it use?
`var`を使うときは次のようなとき

* 値を見れば型が明らかなとき (`var count = 5;`なら`int`とすぐわかる)

* コードが読みやすくなるとき

* 名前の長い複雑な型を使うとき

逆に普通に書いたほうが良いとき

* どの型なのかを特にはっきりさせたいとき

* 学び始めたばかりのとき


## 