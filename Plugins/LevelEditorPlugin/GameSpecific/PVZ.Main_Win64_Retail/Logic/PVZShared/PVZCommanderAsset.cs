using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZCommanderAssetData")]
	public class PVZCommanderAsset : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZCommanderAsset";

		public PVZCommanderAsset(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

