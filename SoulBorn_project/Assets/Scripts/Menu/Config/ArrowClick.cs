using UnityEngine;

public class ArrowClick : MonoBehaviour
{
    public OptionsManager optionsManager;

    public enum TipoOpcao { Resolucao, Tela, Brilho }
    public TipoOpcao opcao;

    public enum Direcao { Proximo, Anterior }
    public Direcao direcao;

    void OnMouseDown()
    {
        if (optionsManager == null) return;

        if (opcao == TipoOpcao.Resolucao)
        {
            if (direcao == Direcao.Proximo) optionsManager.ResolutionNext();
            else optionsManager.ResolutionPrevious();
        }
        else if (opcao == TipoOpcao.Tela)
        {
            if (direcao == Direcao.Proximo) optionsManager.ScreenNext();
            else optionsManager.ScreenPrevious();
        }
        else if (opcao == TipoOpcao.Brilho)
        {
            if (direcao == Direcao.Proximo) optionsManager.BrightnessNext();
            else optionsManager.BrightnessPrevious();
        }
    }
}