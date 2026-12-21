using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PartBoneData")]
	public class PartBone : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PartBone";

		public PartBone(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

