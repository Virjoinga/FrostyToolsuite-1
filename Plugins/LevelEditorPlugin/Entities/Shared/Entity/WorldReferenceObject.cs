using LevelEditorPlugin.Library;
using FrostySdk.Attributes;
using FrostySdk.IO;
using LevelEditorPlugin.Editors;
using LevelEditorPlugin.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LevelEditorPlugin.Entities
{
    [EntityBinding(DataType = "WorldReferenceObjectData")]
    public class WorldReferenceObject : SubWorldReferenceObject
    {
        public new dynamic Data => data;
        public new Assets.SubWorld Blueprint => blueprint as Assets.SubWorld;
        public Assets.SubWorld World { get; private set; }

        public WorldReferenceObject(Guid assetGuid, dynamic data, EbxAsset ebxAsset, EntityWorld inWorld)
            : base(CreateData(assetGuid, (object)data, ebxAsset), null, inWorld)
        {
        }

        private static object CreateData(Guid assetGuid, dynamic worldData, EbxAsset ebxAsset)
        {
            dynamic objData = PluginDataTypes.CreateWorldReferenceObjectData();
            objData.Blueprint = new FrostySdk.Ebx.PointerRef(new FrostySdk.IO.EbxImportReference() { FileGuid = assetGuid, ClassGuid = worldData.GetInstanceGuid().ExportedGuid });
            objData.WorldData = worldData;
            objData.AutoLoad = true;
            objData.EbxAsset = ebxAsset;
            return objData;
        }

        protected override void Initialize()
        {
            blueprint = LoadedAssetManager.Instance.LoadAsset<Assets.SubWorld>(Data.Blueprint.External.FileGuid, Data.WorldData, Data.EbxAsset);

            string networkRegistryName = $"{blueprint.Data.Name}_networkregistry_win32";
            string meshVariationName = $"{blueprint.Data.Name}/MeshVariationDb_Win32";

            NetworkRegistry = LoadedAssetManager.Instance.LoadAsset<Assets.NetworkRegistryAsset>(networkRegistryName);
            MeshVariationDatabase = LoadedAssetManager.Instance.LoadAsset<Assets.MeshVariationDatabase>(meshVariationName);
        }

        public override object GetPropertyGridData()
        {
            return Data.WorldData;
        }
    }
}
