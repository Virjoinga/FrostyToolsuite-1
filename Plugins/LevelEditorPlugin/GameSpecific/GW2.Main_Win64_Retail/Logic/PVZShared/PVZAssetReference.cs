using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZAssetReferenceData")]
	public class PVZAssetReference : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZAssetReference";

		public PVZAssetReference(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

