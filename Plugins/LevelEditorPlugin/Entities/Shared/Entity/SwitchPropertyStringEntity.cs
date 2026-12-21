using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "SwitchPropertyStringEntityData")]
	public class SwitchPropertyStringEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SwitchPropertyString";
		public override dynamic Realm => Data.Realm;
		public override IEnumerable<ConnectionDesc> Properties
		{
			get => new List<ConnectionDesc>()
			{
				new ConnectionDesc("StringOut", Direction.Out)
			};
		}

		public SwitchPropertyStringEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

