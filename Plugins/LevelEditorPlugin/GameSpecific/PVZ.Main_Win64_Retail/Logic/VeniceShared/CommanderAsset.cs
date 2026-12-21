using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "CommanderAssetData")]
	public class CommanderAsset : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "CommanderAsset";

		public CommanderAsset(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

