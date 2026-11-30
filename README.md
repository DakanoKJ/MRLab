# MRLab — Unity-проект (смешанная реальность)

Учебный Unity-проект (Unity 6000.3.7f1) для практики работы с Git.

## Настройки Git
- Serialization: Force Text (сцены и ассеты в текстовом YAML)
- Version Control: Visible Meta Files

## Проверка
1. Открыть проект в Unity Hub.
2. Открыть сцену `Assets/Scenes/Main.unity`.
3. Сцена содержит Main Camera, Directional Light и (в соответствующих ветках) объект Cube.

## Автоматический рендер (headless)
`Unity.exe -batchmode -quit -projectPath . -executeMethod SceneShot.Capture -outDir Docs -outName scene.png`

Редакторные скрипты `Assets/Editor/SceneSetup.cs` и `SceneShot.cs`.
