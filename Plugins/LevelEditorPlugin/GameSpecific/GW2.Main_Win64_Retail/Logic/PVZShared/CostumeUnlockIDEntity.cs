using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CostumeUnlockIDEntityData")]
	public class CostumeUnlockIDEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "CostumeUnlockID";

		public CostumeUnlockIDEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

