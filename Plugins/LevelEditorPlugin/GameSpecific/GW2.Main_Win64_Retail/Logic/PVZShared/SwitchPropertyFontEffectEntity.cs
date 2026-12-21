using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SwitchPropertyFontEffectEntityData")]
	public class SwitchPropertyFontEffectEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SwitchPropertyFontEffect";
		public override dynamic Realm => Data.Realm;

		public SwitchPropertyFontEffectEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

