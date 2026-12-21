using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SwitchCharacterCustomizationEntityData")]
	public class SwitchCharacterCustomizationEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SwitchCharacterCustomization";
		public override dynamic Realm => Data.Realm;

		public SwitchCharacterCustomizationEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

