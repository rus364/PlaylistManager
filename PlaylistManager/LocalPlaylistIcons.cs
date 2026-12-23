internal static class LocalPlaylistIcons {
 internal static UnityEngine.Sprite Read(string name) {
  using var stream=typeof(LocalPlaylistIcons).Assembly.GetManifestResourceStream(name);
  if(stream==null)return null;
  using var buffer=new System.IO.MemoryStream();
  stream.CopyTo(buffer);
  return FromBytes(buffer.ToArray()); } internal static UnityEngine.Sprite FromBytes(byte[] data){ var tex=new UnityEngine.Texture2D(2,2);
  if(!UnityEngine.ImageConversion.LoadImage(tex,data)) {UnityEngine.Object.Destroy(tex);return null;}
  return UnityEngine.Sprite.Create(tex,new UnityEngine.Rect(0,0,tex.width,tex.height),new UnityEngine.Vector2(.5f,.5f));
 }
}
