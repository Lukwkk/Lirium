using System;
using System.Collections.Generic;

// Representa um único capítulo/subcapítulo do chapters.json.
// Cada capítulo (ou subcapítulo) tem seu próprio personagem jogável,
// ícone e imagem de fundo pro menu "Iniciar Jogo".
[Serializable]
public class ChapterInfo
{
    // Precisa bater com "chapterId" salvo no SaveData (ex: "prologo", "cap1_sub2")
    public string id;

    // Chave de localização exibida no menu (ex: "chapters.prologo.name")
    // Usa o mesmo LocalizationManager.GetText(...) já existente no projeto.
    public string nameKey;

    // Id do personagem jogável nesse capítulo (informativo, pode ser usado
    // em outras telas além do ícone do save, ex: inventário/HUD).
    public string characterId;

    // Caminho dentro de uma pasta "Resources" (sem extensão) pro ícone do
    // personagem mostrado no slot de save. Ex: "Chapters/Icons/prologo_icon"
    public string characterIconPath;

    // Caminho dentro de uma pasta "Resources" (sem extensão) pra imagem de
    // fundo do frame do save. Ex: "Chapters/Backgrounds/prologo_bg"
    public string backgroundPath;
}

// O JsonUtility do Unity não desserializa arrays na raiz do JSON, por isso
// usamos esse wrapper (igual ItemDatabaseWrapper).
[Serializable]
public class ChapterDatabaseWrapper
{
    public List<ChapterInfo> chapters;
}
