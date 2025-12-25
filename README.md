# GetAllPropertyValues

## 说明

可以为有 `GetAllPropertyValues` Attribute 的类，生成一个扩展方法。

该方法返回该类的所有 `public` `string` 有 getter 的属性列表。具体返回类型为 `IEnumerable<KeyValuePair<string, string>>` , `Key` 是属性名称， `Value` 是属性的值。

基本类型有: `string` .

支持获取 `IEnumerable<T>` , `T` 中的基本类型属性。

支持获取 `T` , `T` 中的基本类型属性。

支持获取在父类定义的属性。

可以通过在特定属性声明 `GetAllPropertyValuesIgnore` Attribute, 忽略该属性。

## 打包

把 GetAllPropertyValues.Generator 和 GetAllPropertyValues.Abstraction 打包即可。

```
dotnet pack -c Release
```
