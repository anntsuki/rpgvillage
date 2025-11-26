#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

public class ItemEditor : EditorWindow
{
    // ===== 数据 =====
    private itemDataList_SO dataBase;
    private List<ItemDetail_SO> allItems = new();
    private List<ItemDetail_SO> viewItems = new();
    private ItemDetail_SO activeItem;

    // ===== UI =====
    private ListView listView;
    private ScrollView itemDetailsSection;   // "ItemDetails"
    private VisualElement subInspector;      // "SubInspector"
    private VisualElement iconPreview;       // "IconPreview"
    private Label selectedTypeLabel;         // "SelectedType"
    private VisualElement typeDropdownHost;  // "TypeDropdownHost"
    private TextField newItemName;           // "NewItemName"
    private TextField searchField;           // "SearchField"

    private List<Type> subTypes;
    private int selectedTypeIndex = 0;

    private Sprite defaultIcon;

    private const string UxmlPath = "Assets/Editor/UI Builder/ItemEditor.uxml";
    private const string FallbackCreateFolder = "Assets/DB/Items";

    [MenuItem("M Studio/ItemEditor")]
    public static void Open() => GetWindow<ItemEditor>("ItemEditor");

    // ---------- 小工具：统一设置背景图（等价 ScaleToFit） ----------
    private static void FitSpriteBackground(VisualElement ve, Sprite spr)
    {
        if (ve == null) return;
        ve.style.backgroundImage = spr != null ? new StyleBackground(spr) : (StyleBackground)null;
        ve.style.backgroundRepeat = new BackgroundRepeat(Repeat.NoRepeat, Repeat.NoRepeat);
#if UNITY_2022_2_OR_NEWER
        // ve.style.backgroundPosition = new BackgroundPosition(BackgroundPositionKeyword.Center);
#else
        ve.style.backgroundPositionX = new BackgroundPositionX(BackgroundPositionKeyword.Center);
        ve.style.backgroundPositionY = new BackgroundPositionY(BackgroundPositionKeyword.Center);
#endif
        ve.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Contain);
    }

    // ================= 初始化 =================
    private void CreateGUI()
    {
        var uxml = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(UxmlPath);
        rootVisualElement.Clear();
        if (uxml != null) rootVisualElement.Add(uxml.Instantiate());
        else rootVisualElement.Add(new Label($"Missing UXML: {UxmlPath}"));

        defaultIcon = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/M Studio/Art/Items/Icons/icon_M.png");

        // 引用
        listView           = rootVisualElement.Q<ListView>("ListView");
        itemDetailsSection = rootVisualElement.Q<ScrollView>("ItemDetails");
        subInspector       = rootVisualElement.Q<VisualElement>("SubInspector");
        iconPreview        = rootVisualElement.Q<VisualElement>("IconPreview");
        selectedTypeLabel  = rootVisualElement.Q<Label>("SelectedType");
        typeDropdownHost   = rootVisualElement.Q<VisualElement>("TypeDropdownHost");
        newItemName        = rootVisualElement.Q<TextField>("NewItemName");
        searchField        = rootVisualElement.Q<TextField>("SearchField");

        EnsureDetailsMountPoints();

        var createBtn   = rootVisualElement.Q<Button>("CreateBtn");
        var addBtn      = rootVisualElement.Q<Button>("AddButton");
        var deleteBtn   = rootVisualElement.Q<Button>("DeleteButton");
        var clearSearch = rootVisualElement.Q<Button>("ClearSearchBtn");

        if (createBtn   != null) createBtn.clicked   += CreateItemFromToolbar;
        if (addBtn      != null) addBtn.clicked      += ShowAddMenu;
        if (deleteBtn   != null) deleteBtn.clicked   += DeleteSelected;
        if (clearSearch != null) clearSearch.clicked += () =>
        {
            if (searchField != null) { searchField.value = ""; ApplySearch(); }
        };

        BuildSubtypeDropdown();
        LoadDatabase();
        BuildListView();
        ApplySearch();

        SetDetailsVisible(false);
    }

    // ================= 自动补齐右侧挂点 =================
    private void EnsureDetailsMountPoints()
    {
        if (itemDetailsSection == null)
        {
            itemDetailsSection = new ScrollView { name = "ItemDetails" };
            itemDetailsSection.style.flexGrow = 1;
            rootVisualElement.Add(itemDetailsSection);
        }

        if (selectedTypeLabel == null)
        {
            selectedTypeLabel = new Label("(No Selection)") { name = "SelectedType" };
            selectedTypeLabel.style.color = new Color(0.85f, 0.85f, 0.85f);
            selectedTypeLabel.style.marginLeft = 4;
            selectedTypeLabel.style.marginBottom = 4;
            itemDetailsSection.Add(selectedTypeLabel);
        }

        if (iconPreview == null)
        {
            iconPreview = new VisualElement { name = "IconPreview" };
            iconPreview.style.width = 84;
            iconPreview.style.height = 84;
            iconPreview.style.marginLeft = 4;
            iconPreview.style.marginTop = 4;
            iconPreview.style.marginBottom = 4;
            var c = new Color(0.13f, 0.13f, 0.13f);
            iconPreview.style.borderLeftWidth = 1;
            iconPreview.style.borderRightWidth = 1;
            iconPreview.style.borderTopWidth = 1;
            iconPreview.style.borderBottomWidth = 1;
            iconPreview.style.borderLeftColor = c;
            iconPreview.style.borderRightColor = c;
            iconPreview.style.borderTopColor = c;
            iconPreview.style.borderBottomColor = c;
            itemDetailsSection.Add(iconPreview);
        }

        if (subInspector == null)
        {
            subInspector = new VisualElement { name = "SubInspector" };
            subInspector.style.flexGrow = 1;
            subInspector.style.marginLeft = 4;
            subInspector.style.marginRight = 4;
            subInspector.style.marginBottom = 4;
            subInspector.style.paddingLeft = 6;
            subInspector.style.paddingRight = 6;
            subInspector.style.paddingTop = 6;
            subInspector.style.paddingBottom = 6;
            var c = new Color(0.13f, 0.13f, 0.13f);
            subInspector.style.borderLeftWidth = 1;
            subInspector.style.borderRightWidth = 1;
            subInspector.style.borderTopWidth = 1;
            subInspector.style.borderBottomWidth = 1;
            subInspector.style.borderLeftColor = c;
            subInspector.style.borderRightColor = c;
            subInspector.style.borderTopColor = c;
            subInspector.style.borderBottomColor = c;
            itemDetailsSection.Add(subInspector);
        }
    }

    // ================= 数据库 =================
    private void LoadDatabase()
    {
        var guids = AssetDatabase.FindAssets("t:itemDataList_SO");
        if (guids.Length == 0)
        {
            dataBase = CreateInstance<itemDataList_SO>();
            var folder = GetCreateFolder();
            EnsureFolder(folder);
            var dbPath = AssetDatabase.GenerateUniqueAssetPath($"{folder}/ItemDatabase.asset");
            AssetDatabase.CreateAsset(dataBase, dbPath);
            AssetDatabase.SaveAssets();
        }
        else
        {
            var path = AssetDatabase.GUIDToAssetPath(guids[0]);
            dataBase = AssetDatabase.LoadAssetAtPath<itemDataList_SO>(path);
        }

        dataBase.itemDetailsList ??= new List<ItemDetail_SO>();
        allItems = dataBase.itemDetailsList;
        EditorUtility.SetDirty(dataBase);
    }

    // ================= 子类下拉 =================
    private void BuildSubtypeDropdown()
    {
        subTypes = TypeCache.GetTypesDerivedFrom<ItemDetail_SO>()
                            .Where(t => !t.IsAbstract && !t.IsGenericType)
                            .OrderBy(t => t.Name).ToList();

        if (typeDropdownHost == null) return;

        typeDropdownHost.Clear();
        if (subTypes.Count == 0)
        {
            typeDropdownHost.Add(new Label("No subclasses found."));
            selectedTypeIndex = 0;
            return;
        }

        var choices = subTypes.Select(t => t.Name).ToList();
        var popup = new PopupField<string>("Type", choices, 0);
        popup.RegisterValueChangedCallback(evt =>
        {
            selectedTypeIndex = Mathf.Clamp(choices.IndexOf(evt.newValue), 0, choices.Count - 1);
        });
        typeDropdownHost.Add(popup);
        selectedTypeIndex = 0;
    }

    // ================= 列表 =================
    private void BuildListView()
    {
        if (listView == null)
        {
            listView = new ListView { name = "ListView" };
            listView.style.flexGrow = 1;
            rootVisualElement.Add(listView);
        }

        listView.fixedItemHeight = 60;
        listView.selectionType = SelectionType.Single;

        listView.makeItem = () =>
        {
            var row  = new VisualElement { style = { flexDirection = FlexDirection.Row, paddingLeft = 4, paddingRight = 4 } };
            var icon = new VisualElement { name = "Icon" };
            icon.style.width = 48; icon.style.height = 48;
            icon.style.marginTop = 6; icon.style.marginBottom = 6; icon.style.marginRight = 8;

            var col  = new VisualElement { style = { flexGrow = 1, flexDirection = FlexDirection.Column } };
            var name = new Label { name = "Name", style = { color = Color.white, unityFontStyleAndWeight = FontStyle.Bold } };
            var meta = new Label { name = "Meta", style = { color = new Color(0.82f,0.82f,0.82f) } };
            col.Add(name); col.Add(meta);

            row.Add(icon); row.Add(col);
            return row;
        };

        listView.bindItem = (e, i) =>
        {
            if (i < 0 || i >= viewItems.Count) return;
            var item = viewItems[i];

            var iconVe = e.Q<VisualElement>("Icon");
            var nameLb = e.Q<Label>("Name");
            var metaLb = e.Q<Label>("Meta");

            var spr = item != null ? (item.worldSprite ?? item.icon ?? defaultIcon) : defaultIcon;
            FitSpriteBackground(iconVe, spr);

            if (nameLb != null) nameLb.text = item ? item.locKeyName : "(null)";
            if (metaLb != null) metaLb.text = item ? $"<{item.GetType().Name}>  ID:{item.id}  Buy:{item.buyPrice}" : "";
        };

        // 新事件名：selectionChanged
        listView.selectionChanged -= OnListSelectionChange;
        listView.selectionChanged += OnListSelectionChange;

        if (searchField != null)
            searchField.RegisterValueChangedCallback(_ => ApplySearch());
    }

    // ================= 选中变更 =================
    private void OnListSelectionChange(IEnumerable<object> selected)
    {
        activeItem = selected?.FirstOrDefault() as ItemDetail_SO;

        if (activeItem == null)
        {
            SetDetailsVisible(false);
            selectedTypeLabel.text = "(No Selection)";
            FitSpriteBackground(iconPreview, null);
            subInspector.Clear();
            return;
        }

        GetItemDetails();
        SetDetailsVisible(true);
    }

    // ================= 刷新详情 =================
    private void GetItemDetails()
    {
        EnsureDetailsMountPoints();
        if (activeItem == null) return;

        selectedTypeLabel.text = $"{activeItem.locKeyName}  <{activeItem.GetType().Name}>";
        var spr = activeItem.worldSprite ?? activeItem.icon ?? defaultIcon;
        FitSpriteBackground(iconPreview, spr);

        subInspector.Clear();
        subInspector.Add(new InspectorElement(activeItem));
    }

    // ================= 创建（工具条） =================
    private void CreateItemFromToolbar()
    {
        if (subTypes == null || subTypes.Count == 0) return;
        var type = subTypes[Mathf.Clamp(selectedTypeIndex, 0, subTypes.Count - 1)];
        var nameInput = newItemName != null ? newItemName.value : null;
        CreateItemOfType(type, nameInput);
    }

    // ================= 创建（“＋”菜单） =================
    private void ShowAddMenu()
    {
        var types = subTypes ?? new List<Type>();
        if (types.Count == 0)
        {
            EditorUtility.DisplayDialog("No Subclasses", "No subclasses of ItemDetail_SO found.", "OK");
            return;
        }

        var menu = new GenericMenu();
        foreach (var t in types)
            menu.AddItem(new GUIContent(t.Name), false, () => CreateItemOfType(t, null));
        menu.ShowAsContext();
    }

    private void CreateItemOfType(Type type, string nameInput)
    {
        var folder = GetCreateFolder();
        EnsureFolder(folder);

        var obj = ScriptableObject.CreateInstance(type) as ItemDetail_SO;
        if (obj == null) return;

        obj.id = allItems.Count > 0 ? allItems.Where(i => i != null).DefaultIfEmpty().Max(i => i?.id ?? -1) + 1 : 0;
        obj.locKeyName = string.IsNullOrWhiteSpace(nameInput) ? $"New {type.Name}" : nameInput.Trim();
        obj.icon = defaultIcon;

        var path = AssetDatabase.GenerateUniqueAssetPath($"{folder}/{SanitizeFileName(obj.locKeyName)}.asset");
        AssetDatabase.CreateAsset(obj, path);

        Undo.RecordObject(dataBase, "Add Item");
        allItems.Add(obj);
        EditorUtility.SetDirty(dataBase);
        AssetDatabase.SaveAssets();

        // ✅ 创建后清空搜索，防止被过滤
        if (searchField != null && !string.IsNullOrEmpty(searchField.value))
            searchField.SetValueWithoutNotify(string.Empty);

        ApplySearch();
        var idx = viewItems.IndexOf(obj);
        if (idx >= 0 && listView != null) listView.SetSelection(idx);
        Selection.activeObject = obj;
    }

    // ================= 删除 =================
    private void DeleteSelected()
    {
        if (activeItem == null) return;

        var path = AssetDatabase.GetAssetPath(activeItem);
        if (!EditorUtility.DisplayDialog("Delete Item",
            $"Delete '{activeItem.locKeyName}'?\n{path}", "Delete", "Cancel")) return;

        Undo.RecordObject(dataBase, "Remove Item");
        allItems.Remove(activeItem);
        EditorUtility.SetDirty(dataBase);

        if (!string.IsNullOrEmpty(path)) AssetDatabase.DeleteAsset(path);
        AssetDatabase.SaveAssets();

        activeItem = null;
        ApplySearch();
        SetDetailsVisible(false);
        selectedTypeLabel.text = "(No Selection)";
        FitSpriteBackground(iconPreview, null);
        subInspector.Clear();
    }

    // ================= 搜索 =================
    private void ApplySearch()
    {
        var q = (searchField?.value ?? "").Trim().ToLowerInvariant();

        if (string.IsNullOrEmpty(q))
        {
            viewItems = allItems.Where(i => i != null).OrderBy(i => i.id).ToList();
        }
        else
        {
            viewItems = allItems.Where(i =>
                i != null &&
                (
                    (i.locKeyName ?? "").ToLowerInvariant().Contains(q) ||
                    (i.locKeyDesc ?? "").ToLowerInvariant().Contains(q) ||
                    i.id.ToString() == q ||
                    (i.tags != null && i.tags.Any(t => (t ?? "").ToLowerInvariant().Contains(q)))
                )).OrderBy(i => i.id).ToList();
        }

        if (listView != null)
        {
            listView.itemsSource = viewItems;
            listView.Rebuild();
        }

        if (activeItem != null && !viewItems.Contains(activeItem))
        {
            activeItem = null;
            SetDetailsVisible(false);
            selectedTypeLabel.text = "(No Selection)";
            FitSpriteBackground(iconPreview, null);
            subInspector.Clear();
        }
    }

    // ================= 工具 =================
    private void SetDetailsVisible(bool vis)
    {
        if (itemDetailsSection != null) itemDetailsSection.visible = vis;
    }

    private string GetCreateFolder()
    {
        if (dataBase != null)
        {
            var so = new SerializedObject(dataBase);
            var p = so.FindProperty("autoCreateFolder");
            if (p != null && !string.IsNullOrEmpty(p.stringValue)) return p.stringValue;
        }
        return FallbackCreateFolder;
    }

    private static void EnsureFolder(string folder)
    {
        if (string.IsNullOrEmpty(folder)) return;
        if (AssetDatabase.IsValidFolder(folder)) return;
        System.IO.Directory.CreateDirectory(folder);
        AssetDatabase.Refresh();
    }

    private static string SanitizeFileName(string s)
    {
        foreach (var c in System.IO.Path.GetInvalidFileNameChars()) s = s.Replace(c, '_');
        return string.IsNullOrWhiteSpace(s) ? "Item" : s;
    }
}
#endif
