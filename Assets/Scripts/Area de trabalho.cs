using System.IO;
using UnityEngine;

public class Areadetrabalho : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        CriarNovoSave("Its Over");
    }
    public void CriarNovoSave(string conteudo)
    {
        string desktop = System.Environment.GetFolderPath(System.Environment.SpecialFolder.Desktop);

        int contador = 1;
        string caminhoCompleto;

        // Verifica se save_1.txt já existe; se existir, tenta save_2.txt e assim por diante
        do
        {
            string nomeDoArquivo = $"save_{contador}.txt";
            caminhoCompleto = Path.Combine(desktop, nomeDoArquivo);
            contador++;
        }
        while (File.Exists(caminhoCompleto));

        // Cria e escreve o arquivo na Área de Trabalho
        File.WriteAllText(caminhoCompleto, conteudo);

        Debug.Log("Arquivo criado na Área de Trabalho: " + caminhoCompleto);
    }
}
