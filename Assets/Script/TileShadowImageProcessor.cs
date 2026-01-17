using UnityEngine;
using System;

public class TileShadowImageProcessor
{
    [HideInInspector] public string totalPath;
    RenderTexture tempTexture;      // 중간 결과
    RenderTexture resultTexture;

    private ComputeShader _minFilterShader;
    private ComputeShader _blurShader;
    private int _blurRadius = 10;

    
    DateTime startTime;

    public void SetMinFilterShader(ComputeShader shader)
    {
        _minFilterShader = shader;
    }

    public void SetBlurShader(ComputeShader blurShader, int blurRadius)
    {
        _blurShader = blurShader;
        _blurRadius = blurRadius;
    }
    
    public RenderTexture GenerateShadowImage(Texture2D sourceTexture,
                 int minFilterIterations, int blurIterations )
    {
        startTime = DateTime.Now;
        resultTexture = new RenderTexture(sourceTexture.width, sourceTexture.height, 0, RenderTextureFormat.ARGB32);

        Debug.Assert(_minFilterShader != null);
        Debug.Assert(_blurShader != null);
        if (sourceTexture == null || _minFilterShader == null) 
            return resultTexture;
        
        // 결과를 담을 텍스처 설정
        resultTexture.enableRandomWrite = true;
        resultTexture.Create();
        // Debug.Log($"resultTexture Size: {resultTexture.width} x {resultTexture.height}");

        // 임시 텍스쳐에 소스 텍스쳐 복사
        tempTexture = new RenderTexture(sourceTexture.width, sourceTexture.height, 0, RenderTextureFormat.ARGB32);
        Graphics.Blit(sourceTexture, tempTexture);

        // 최소값 필터를 반복적으로 적용
        for (int i = 0; i < minFilterIterations; i++)
            ApplyMinimumFilter();

        // 그 다음 블러 필터를 적용
        for (int i = 0; i < blurIterations; i++)
            ApplyBlurFilter();
        
        return resultTexture;
    }

    void ApplyMinimumFilter()
    {
        int kernelHandle = _minFilterShader.FindKernel("MinimumFilter");

        // 텍스처 크기와 관련된 변수를 컴퓨트 셰이더에 전달
        _minFilterShader.SetInts("textureSize", new int[] { tempTexture.width, tempTexture.height });

        // 컴퓨트 셰이더에 입력 텍스처와 출력 텍스처 설정
        _minFilterShader.SetTexture(kernelHandle, "SourceTexture", tempTexture);
        _minFilterShader.SetTexture(kernelHandle, "ResultTexture", resultTexture);

        // 컴퓨트 셰이더 실행 (8x8 스레드 그룹)
        _minFilterShader.Dispatch(kernelHandle, tempTexture.width / 8, tempTexture.height / 8, 1);

        // 중간 결과를 다음 반복에서 입력으로 사용하기 위해 텍스처 교체
        Graphics.Blit(resultTexture, tempTexture);
    }

    void ApplyBlurFilter()
    {
        int kernelHandle = _blurShader.FindKernel("ApplyBlur");

        // 텍스처 크기와 관련된 변수를 컴퓨트 셰이더에 전달
        _blurShader.SetInts("textureSize", new int[] { tempTexture.width, tempTexture.height });
        _blurShader.SetInt("blurRadius", _blurRadius);

        // 컴퓨트 셰이더에 입력 텍스처와 출력 텍스처 설정
        _blurShader.SetTexture(kernelHandle, "SourceTexture", tempTexture);
        _blurShader.SetTexture(kernelHandle, "ResultTexture", resultTexture);

        // 컴퓨트 셰이더 실행 (8x8 스레드 그룹)
        _blurShader.Dispatch(kernelHandle, tempTexture.width / 8, tempTexture.height / 8, 1);

        // 중간 결과를 다음 반복에서 입력으로 사용하기 위해 텍스처 교체
        Graphics.Blit(resultTexture, tempTexture);
    }

    //void ApplyGaussianBlur()
    //{
    //    int kernelHandleHorizontal = gaussianBlurShader.FindKernel("GaussianBlurHorizontal");
    //    int kernelHandleVertical = gaussianBlurShader.FindKernel("GaussianBlurVertical");
    //    intermediateTexture = new RenderTexture(tempTexture);
    //    intermediateTexture.enableRandomWrite = true;
    //    intermediateTexture.Create();

    //    float[] weights = CalculateGaussianWeights(blurRadius);
    //    gaussianBlurShader.SetFloats("weights", weights);
    //    gaussianBlurShader.SetInt("blurRadius", blurRadius);
    //    gaussianBlurShader.SetInts("textureSize", new int[] { sourceTexture.width, sourceTexture.height });

    //    // Horizontal Blur
    //    gaussianBlurShader.SetTexture(kernelHandleHorizontal, "SourceTexture", tempTexture);
    //    gaussianBlurShader.SetTexture(kernelHandleHorizontal, "ResultTexture", intermediateTexture);
    //    gaussianBlurShader.Dispatch(kernelHandleHorizontal, sourceTexture.width / 8, sourceTexture.height / 8, 1);

    //    // Graphics.Blit(resultTexture, tempTexture);

    //    // Vertical Blur
    //    gaussianBlurShader.SetTexture(kernelHandleVertical, "SourceTexture", intermediateTexture);
    //    gaussianBlurShader.SetTexture(kernelHandleVertical, "ResultTexture", resultTexture);
    //    gaussianBlurShader.Dispatch(kernelHandleVertical, sourceTexture.width / 8, sourceTexture.height / 8, 1);
    //}

    //float[] CalculateGaussianWeights(int radius)
    //{
    //    float[] weights = new float[radius + 1];
    //    float sigma = radius / 2.0f;
    //    float sum = 0.0f;
    //    for (int i = 0; i <= radius; i++)
    //    {
    //        weights[i] = Mathf.Exp(-0.5f * (i * i) / (sigma * sigma));
    //        sum += weights[i] * (i == 0 ? 1 : 2);
    //    }
    //    for (int i = 0; i <= radius; i++)
    //    {
    //        weights[i] /= sum;
    //    }
    //    gaussianFilter = weights;
    //    return weights;
    //}
}
