using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;
using Exception = System.Exception;

namespace IndibidSdk.Runtime.Utilities
{
    public interface IAssetBundleOwner
    {
        public Coroutine StartCoroutine(IEnumerator routine);
        public void StopCoroutine(Coroutine routine);
    }

    public interface IAssetBundleLoader
    {
        public void LoadAssetBundle(string bundlePath, bool isRemote);
        public void ReleaseAllBundles();
        public Action<float> OnProgress { get; set; } // Event to notify progress
        public Action<string> OnError { get; set; } // Event to notify error
        public Action<AssetBundle> OnComplete { get; set; } // Event to notify completion
        public Action OnStartLoading { get; set; } // Event to notify loading started
    }
    
    public class IBAssetBundleLoader : IAssetBundleLoader
    {
        private class BundleInfo
        {
            public string Id { get; set; }
            public AssetBundle Bundle { get; set; }
        }
        
        public Action<float> OnProgress { get; set; } // Event to notify progress
        public Action<string> OnError { get; set; } // Event to notify error
        public Action<AssetBundle> OnComplete { get; set; }// Event to notify completion
        public Action OnStartLoading { get; set; }// Event to notify loading started
        
        public IAssetBundleOwner Owner { get; set; }

        private readonly Dictionary<string, BundleInfo> m_CachedBundles = new Dictionary<string, BundleInfo>();
        private BundleInfo m_CurrentBundle;
        private Coroutine m_LoadCoroutine;

        public IBAssetBundleLoader() { }
        public IBAssetBundleLoader(IAssetBundleOwner owner) : base()
        {
            Owner = owner;
        }

        // Call this to load an AssetBundle
        public void LoadAssetBundle(string bundlePath, bool isRemote)
        {
            if (Owner == null)
            {
                IBDebug.LogError($"An asset bundle loader must have a designated Owner implementing {nameof(IAssetBundleOwner)}");
                return;
            }
            
            if (m_LoadCoroutine != null)
                Owner.StopCoroutine(m_LoadCoroutine);

            m_LoadCoroutine = Owner.StartCoroutine(LoadAssetBundle_Co(bundlePath, isRemote));
        }

        private IEnumerator LoadAssetBundle_Co(string bundlePath, bool isRemote)
        {
            if (m_CurrentBundle != null)
            {
                yield return ReleaseBundleAsync(m_CurrentBundle);
                m_CurrentBundle = null;
            }
            
            OnStartLoading?.Invoke();
            yield return Owner.StartCoroutine(isRemote ? LoadFromRemote(bundlePath) : LoadFromLocal(bundlePath));
            m_LoadCoroutine = null;
        }

        // Load AssetBundle from remote URL
        private IEnumerator LoadFromRemote(string url)
        {
            IBDebug.LogCtx($"Loading remote bundle from URL {url}", Owner as UnityEngine.Object);
            UnityWebRequest request = UnityWebRequestAssetBundle.GetAssetBundle(url);
            var operation = request.SendWebRequest();

            while (!operation.isDone)
            {
                OnProgress?.Invoke(request.downloadProgress);
                yield return null;
            }

            if (request.result != UnityWebRequest.Result.Success)
            {
                OnError?.Invoke($"Error downloading bundle from URL: {request.error}");
            }
            else
            {
                AssetBundle bundle = DownloadHandlerAssetBundle.GetContent(request);
                CacheBundle(url, new BundleInfo() { Id = url, Bundle = bundle});
                OnComplete?.Invoke(bundle);
            }
        }

        // Load AssetBundle from local storage
        private IEnumerator LoadFromLocal(string bundlePath)
        {
            IBDebug.LogCtx($"Loading local bundle from path {bundlePath}", Owner as UnityEngine.Object);
            var startTime = Time.time;
            AssetBundleCreateRequest bundleRequest = AssetBundle.LoadFromFileAsync(bundlePath);

            while (!bundleRequest.isDone)
            {
                OnProgress?.Invoke(bundleRequest.progress);
                yield return null;
            }

            if (bundleRequest.assetBundle == null)
            {
                OnError?.Invoke($"Error loading local bundle: {bundlePath} not found.");
            }
            else
            {
                var endTime = Time.time;
                IBDebug.LogCtx($"Asset bundle loaded in {endTime - startTime} second", Owner as UnityEngine.Object);
                var bundle = bundleRequest.assetBundle;
                CacheBundle(bundlePath, new BundleInfo() { Id = bundlePath, Bundle = bundle});
                OnComplete?.Invoke(bundle);
            }
        }

        private void CacheBundle(string url, BundleInfo bundle)
        {
            m_CurrentBundle = bundle;
            m_CachedBundles.TryAdd(url, bundle);
        }

        private AssetBundleUnloadOperation ReleaseBundleAsync(BundleInfo bundle)
        {
            try
            {
                m_CachedBundles.Remove(bundle.Id);
                return bundle.Bundle.UnloadAsync(true);
            }
            catch (Exception e)
            {
                IBDebug.LogErrorCtx(e.ToString(), Owner as UnityEngine.Object);
            }

            return null;
        }

        public void ReleaseAllBundles()
        {
            m_CurrentBundle = null;
            while (m_CachedBundles.Count > 0)
            {
                var bundle = m_CachedBundles.First();
                ReleaseBundleAsync(bundle.Value);
            }
        }
    }
}
