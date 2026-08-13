using System;
using System.Collections.Generic;

// Representa um único item ou documento do JSON (id, capítulo, nome, descrição)
[Serializable]
public class ItemData
{
    public string id;

    // Capítulo ao qual o item/documento pertence (por enquanto sempre 1)
    public int chapter;

    public string name;
    public string description;
}

// O JsonUtility do Unity não desserializa arrays na raiz do JSON, por isso
// usamos esse wrapper. Agora "items" e "documents" ficam em listas separadas.
[Serializable]
public class ItemDatabaseWrapper
{
    public List<ItemData> items;
    public List<ItemData> documents;
}
