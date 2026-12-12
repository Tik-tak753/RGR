# Середньовічний тир у віртуальній реальності

Навчальний Unity-проєкт з інтерактивним середньовічним двором. Гравець знаходить ключ на столі, відкриває рухому скриню і намагається влучити у три мішені за шість ігрових спроб. Сцена підтримує взаємодію двома віртуальними контролерами, плавне переміщення, кроковий поворот і телепортацію. Просторова панель показує результат, керує підказками й гучністю та дозволяє почати спочатку.

## Системні вимоги

- Unity Hub і редактор **Unity 6000.3.23f1**. Версію фіксує [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt).
- Для Windows x64 потрібні Windows 10 21H1 або новіша версія, процесор із SSE2 та відеокарта з підтримкою DirectX або Vulkan згідно з [вимогами Unity 6.3](https://docs.unity3d.com/6000.3/Documentation/Manual/system-requirements.html).
- Для першого відкриття потрібен доступ до реєстру пакетів Unity або заповнений локальний кеш. Проєкт використовує URP, Input System, XR Interaction Toolkit 3.5.1 і OpenXR. Розв’язані версії залежностей збережено у [packages-lock.json](Packages/packages-lock.json).
- Для демонстрації в редакторі достатньо клавіатури й миші. Перевірки ігрового сценарію виконувалися в XR Device Simulator.

## Запуск

1. Клонуйте репозиторій командою `git clone https://github.com/Tik-tak753/RGR.git`.
2. У Unity Hub виберіть **Add → Add project from disk** та відкрийте теку `RGR`, у якій лежать `Assets`, `Packages` і `ProjectSettings`.
3. Відкрийте проєкт у **6000.3.23f1** і дочекайтеся завершення імпорту ресурсів та компіляції.
4. У вікні **Project** відкрийте [MedievalCannonVR.unity](Assets/Scenes/MedievalCannonVR.unity), натисніть **Play** і клацніть у вікні **Game**. Для перегляду початкового прототипу відкрийте [CannonPrototype.unity](Assets/Scenes/CannonPrototype.unity).

## Керування в симуляторі

| Дія | Клавіші |
| --- | --- |
| Вибрати руку | Утримуйте лівий **Shift** для лівого контролера або **Пробіл** для правого. |
| Переміщатися | Натисніть **1** для режиму стіка. Утримуйте лівий **Shift** і використовуйте **W/A/S/D**. |
| Повернутися або телепортуватися | У режимі стіка утримуйте **Пробіл**. **A/D** повертає гравця. Для телепортації утримуйте **W**, наведіть дугу на дозволену ділянку й відпустіть **W**. |
| Керувати рукою | Натисніть **3** для режиму позиції. Виберіть руку та переміщуйте її клавішами **W/A/S/D** і **Q/E**. |
| Взяти предмет або натиснути кнопку | Утримуйте **G**, щоб взяти предмет, і відпустіть **G**, щоб його залишити. Ліва кнопка миші натискає курок або вибраний елемент панелі. |

Зелене кільце біля замка підказує, коли відпустити ключ. У відкритій скрині ядра вільно перекочуються. Під час роботи з рукояттю зелена дуга відображає ігрову траєкторію. Панель окремо пропонує відновити мішені зі збереженням поточного рахунку або перезапустити сцену з новим запасом ядер.

## Сторонні ресурси

Геометрію двору, рослинність, частину реквізиту, звук влучання та текстуру частинок узято з наборів Kenney за CC0. Ліцензії збережено у [Assets/ThirdParty/Kenney](Assets/ThirdParty/Kenney). Сторінки наборів — [Castle Kit](https://kenney.nl/assets/castle-kit), [Pirate Kit](https://kenney.nl/assets/pirate-kit), [Nature Kit](https://kenney.nl/assets/nature-kit), [Impact Sounds](https://kenney.nl/assets/impact-sounds) та [Particle Pack](https://kenney.nl/assets/particle-pack).

Зразки XR Interaction Toolkit і ресурси Unity UI використовуються у складі Unity-проєкту. Умови Unity та повідомлення про права третіх сторін збережено в [ThirdPartyNotices](ThirdPartyNotices). [Unity Companion License](https://unity.com/legal/licenses/unity-companion-license)

Для шрифту Liberation Sans діє [SIL Open Font License 1.1](Assets/TextMesh%20Pro/Fonts/LiberationSans%20-%20OFL.txt). Стандартний атлас емодзі TextMesh Pro містить графіку EmojiOne. У комплекті збережено [атрибуцію EmojiOne](Assets/TextMesh%20Pro/Sprites/EmojiOne%20Attribution.txt) відповідно до [повідомлення Unity про цей набір](https://github.com/UnityTechnologies/Content-Directories-Benchmark-Sample/blob/main/Third%20Party%20Notices.md).