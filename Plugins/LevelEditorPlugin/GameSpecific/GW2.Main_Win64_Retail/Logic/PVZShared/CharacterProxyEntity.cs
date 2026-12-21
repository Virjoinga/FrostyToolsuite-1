using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CharacterProxyEntityData")]
	public class CharacterProxyEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "CharacterProxy";

		public CharacterProxyEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

